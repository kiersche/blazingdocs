// Run only against an isolated test instance. This creates documents.
import assert from 'node:assert/strict'

const base = new URL('/api/documents', process.argv[2]).href
const get = async path => {
  const response = await fetch(base + path)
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
async function upload(data, status) {
  const body = new FormData()
  body.append('file', new Blob([data], {type:'application/pdf'}), 'Scan_001.pdf')
  const response = await fetch(base, {method:'POST', body})
  assert.equal(response.status, status)
  if (status === 201) return '/' + (await response.json()).id
}

const invoice = (await get('/types')).find(t => t.name === 'Rechnung')
assert.deepEqual(invoice.ancestors, [1,2])
assert.deepEqual(invoice.fields.map(f => f.id), [1,4,2,5,6,7,8,3])
assert.equal(invoice.fields[2].name, 'Rechnungsdatum')
assert.equal(invoice.fields.filter(f => f.isRecommended).length, 4)
await upload('invalid', 400)
const path = await upload(pdf(), 201)
assert.equal(await (await fetch(base + path + '/pdf')).text(), pdf())
const initial = await get(path)
assert.equal(initial.typeId, 1)
assert.equal(initial.reviewed, false)
const put = async (data, status = 200) => {
  const result = await fetch(base + path, {method:'PUT', headers:{'Content-Type':'application/json'}, body:JSON.stringify(data)})
  assert.equal(result.status, status)
  if (status === 200) return result.json()
}
await put({...initial, values:{7:'42'}}, 400)
await put({...initial, typeId:3, values:{7:'xyz'}}, 400)
const saved = await put({...initial, typeId:3, values:{1:'Test',2:'2026-12-16',7:'49,85'}})
assert.equal(saved.values[7], '49.85')
assert.deepEqual(await get(path), saved)
await put(initial, 409)
await put({...saved, typeId:1, values:{}}, 400)
const done = await put({...saved, reviewed:true, values:{1:'Test'}})
assert.equal(done.reviewed, true)
assert.deepEqual((await get(path)).values, {1:'Test'})
await put({...done, reviewed:false})
assert.equal((await get('')).find(d => '/' + d.id === path).reviewedAt, null)
await upload(pdf(), 201)
console.log('Inbox smoke test passed')
