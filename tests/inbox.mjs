// Run only against an isolated test instance. This creates documents.
import assert from 'node:assert/strict'

const base = new URL('/api/documents', process.argv[2]).href
const get = async path => {
  const response = await fetch(path instanceof URL ? path : base + path)
  assert.equal(response.status, 200)
  return response.json()
}
function pdf() {
  const text = 'BT /F1 20 Tf 60 730 Td (Beispielrechnung Dezember) Tj ET'
  const objects = [
    '<</Type/Catalog/Pages 2 0 R>>',
    '<</Type/Pages/Kids[3 0 R]/Count 1>>',
    '<</Type/Page/Parent 2 0 R/MediaBox[0 0 595 842]/Resources<</Font<</F1 4 0 R>>>>/Contents 5 0 R>>',
    '<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>',
    '<</Length ' + text.length + '>>\nstream\n' + text + '\nendstream'
  ]
  let source = '%PDF-1.4\n'
  let xref = 'xref\n0 6\n0000000000 65535 f \n'
  objects.forEach((value, i) => {
    xref += String(source.length).padStart(10, '0') + ' 00000 n \n'
    source += (i + 1) + ' 0 obj\n' + value + '\nendobj\n'
  })
  return source + xref + 'trailer\n<</Size 6/Root 1 0 R>>\nstartxref\n' + source.length + '\n%%EOF'
}
async function upload(data, status, originalFilename = 'Scan_001.pdf') {
  const body = new FormData()
  // Deliberately use the same upload MIME type for every extension.
  body.append('file', new Blob([data], {type:'application/pdf'}), originalFilename)
  const response = await fetch(base, {method:'POST', body})
  assert.equal(response.status, status)
  if (status === 201) return '/' + (await response.json()).id
}

const invoice = (await get(new URL('/api/document-types', base))).find(t => t.name === 'Rechnung')
assert.deepEqual(invoice.ancestors, [1,2])
assert.deepEqual(invoice.fields.map(f => f.id), [1,4,2,5,6,7,8,3])
assert.equal(invoice.fields[2].name, 'Rechnungsdatum')
assert.equal(invoice.fields[2].type, 'Date')
assert.equal(invoice.fields.filter(f => f.isRecommended).length, 4)
await upload('invalid', 400)
await upload('', 400, 'empty.txt')
await upload('bad', 400, 'Scan.PDF')
for (const [filename, mimeType, content] of [
  ['Brief.Entwurf.TXT', 'text/plain', 'Änderung'],
  ['Daten.unbekannt', 'application/octet-stream', new Uint8Array([0, 255, 17])],
  ['README', 'application/octet-stream', 'x']
]) {
  const documentPath = await upload(content, 201, filename)
  const response = await fetch(base + documentPath + '/file')
  assert.equal(response.status, 200)
  assert.equal(response.headers.get('content-type'), mimeType)
  assert.equal(response.headers.get('x-content-type-options'), 'nosniff')
  assert.ok(response.headers.get('content-disposition').startsWith('attachment;'))
  assert.ok(response.headers.get('content-disposition').includes(filename))
  assert.deepEqual(Buffer.from(await response.arrayBuffer()), Buffer.from(content))
}
const path = await upload(pdf(), 201)
const importedDocument = (await get('')).find(document => '/' + document.id === path)
assert.equal(importedDocument.filename, 'Scan_001.pdf')
assert.match(importedDocument.created, /(?:Z|\+00:00)$/)
const fileUrl = base + path + '/file'
const originalFile = await fetch(fileUrl)
assert.equal(originalFile.headers.get('content-type'), 'application/pdf')
assert.equal(await originalFile.text(), pdf())
const firstBytes = await fetch(fileUrl, {headers: {Range: 'bytes=0-4'}})
assert.equal(firstBytes.status, 206)
assert.equal(await firstBytes.text(), '%PDF-')
const change = async (action, data, status = 200) => {
  const result = await fetch(base + path + '/' + action, {
    method: action === 'metadata' ? 'PUT' : 'POST',
    headers: {'Content-Type': 'application/json'}, body: JSON.stringify(data)
  })
  assert.equal(result.status, status)
  if (status === 200) return result.json()
}
const put = (data, status) => change('metadata', data, status)
const imported = await get(path)
assert.equal(imported.typeId, 1)
assert.equal(imported.reviewed, false)
await change('review', {}, 400)
const reviewed = await change('review', {modified: imported.modified})
assert.equal(reviewed.reviewed, true)
assert.deepEqual(reviewed.values, {})
await change('revoke-review', {modified: imported.modified}, 409)
const initial = await change('revoke-review', {modified: reviewed.modified})
assert.equal(initial.reviewed, false)
await change('review', {modified: reviewed.modified}, 409)
await put({...initial, values:{7:'42'}}, 400)
await put({...initial, typeId:9999}, 400)
await put({...initial, values:{1:'bad\0title'}}, 400)
await put({...initial, typeId:3, values:{7:'-79228162514264337593543950335'}}, 400)
await put({...initial, typeId:3, values:{7:'xyz'}}, 400)
await put({...initial, typeId:3, values:{2:'2026-02-29'}}, 400)
const saved = await put({...initial, typeId:3, values:{1:'Test',2:'2026-12-16',7:'49,85'}})
assert.equal(saved.values[2], '2026-12-16')
assert.equal(saved.values[7], '49.85')
assert.deepEqual(await get(path), saved)
await put(initial, 409)
await put({...saved, typeId:1, values:{}}, 400)
assert.equal(saved.reviewed, false)
await change('update-metadata-and-review', {...saved, typeId:9999}, 400)
await change('update-metadata-and-review', initial, 409)
assert.deepEqual(await get(path), saved)
const done = await change('update-metadata-and-review', {
  modified: saved.modified, typeId: saved.typeId, values:{1:'Test'}
})
assert.equal(done.reviewed, true)
assert.deepEqual((await get(path)).values, {1:'Test'})
const reviewedAt = (await get('')).find(document => '/' + document.id === path).reviewedAt
assert.ok(reviewedAt)
const renamed = await put({...done, reviewed:false, values:{1:' Neuer Titel '}})
assert.equal(renamed.reviewed, true)
assert.equal(renamed.values[1], 'Neuer Titel')
assert.equal((await get('')).find(document => '/' + document.id === path).reviewedAt, reviewedAt)
assert.equal(await (await fetch(fileUrl)).text(), pdf())
const reopened = await change('revoke-review', {modified: renamed.modified})
assert.deepEqual(reopened.values, renamed.values)
assert.equal(reopened.reviewed, false)
assert.equal((await get('')).find(d => '/' + d.id === path).reviewedAt, null)
await upload(pdf(), 201)
console.log('Inbox smoke test passed')
