// Only run against an isolated, migrated test server. One document remains after the test.
import assert from 'node:assert/strict'

const base = new URL('/api/', process.argv[2])
async function request(method, path, body, status = 200) {
  const form = body instanceof FormData
  const response = await fetch(new URL(path, base), {
    method,
    headers: form || body === undefined ? {} : { 'Content-Type': 'application/json' },
    body: form ? body : JSON.stringify(body)
  })
  const text = await response.text()
  assert.equal(response.status, status, method + ' ' + path + ' returned ' + response.status + ' ' + text)
  if (status === 201) assert.ok(response.headers.get('Location'))
  if (response.ok && text) return JSON.parse(text)
}
const get = (path, status) => request('GET', path, undefined, status)
const create = (path, data) => request('POST', path, data, 201)
const put = (path, data, status) => request('PUT', path, data, status)
const remove = (path, status = 204) => request('DELETE', path, undefined, status)
const types = 'document-types'
const containers = 'physical-document-containers'
await request('POST', 'categories', {name:'  '}, 400)
const car = await create('categories', {name:' Auto '})
const tax = await create('categories', {name:'Steuer'})
assert.equal(car.name, 'Auto')
assert.ok((await get('categories')).some(item => item.id === car.id))
assert.equal((await put('categories/' + tax.id, {name:'Steuerrelevant'})).name, 'Steuerrelevant')
const room = await create(containers, {name:'Büro'})
const folder = await create(containers, {name:'Rot', parentId:room.id})
await put(containers + '/' + room.id, {...room, parentId:folder.id}, 400)
await remove(containers + '/' + room.id, 409)
assert.equal((await get(containers + '/' + room.id)).parentId, null)
assert.equal((await get(containers)).find(item => item.id === folder.id).parentId, room.id)

await remove(types + '/1', 400)
await put(types + '/1', {name:'Basis', parentId:2}, 400)
const parent = await create(types, {name:'Beleg', parentId:1})
const child = await create(types, {name:'Werkstatt', parentId:parent.id})
const parentPath = types + '/' + parent.id
const childPath = types + '/' + child.id
await put(parentPath, {...parent, parentId:child.id}, 400)
await remove(parentPath, 409)
assert.equal((await put(childPath, {...child, name:'Werkstattbeleg'})).name, 'Werkstattbeleg')
const fields = parentPath + '/property-fields'
const catalog = 'property-fields'
const concurrentFields = await Promise.all(['Prüffeld',' PRÜFFELD '].map(name =>
  fetch(new URL(catalog, base), {method:'POST', headers:{'Content-Type':'application/json'},
    body:JSON.stringify({name, type:'Text'})})))
assert.deepEqual(concurrentFields.map(response => response.status).sort(), [201,409])
const createdField = await concurrentFields.find(response => response.ok).json()
await remove(catalog + '/' + createdField.id)
const definition = {type:'Number', name:'Kilometer'}
await request('POST', catalog, {...definition, type:'Unknown'}, 400)
await request('POST', catalog, {...definition, name:'  '}, 400)
const km = await create(catalog, definition)
const ratio = await create(catalog, {type:'Float', name:'Verbrauch'})
const time = await create(catalog, {type:'DateTime', name:'Termin'})
const kmPath = catalog + '/' + km.id
assert.deepEqual(await get(kmPath + '/document-types'), [])
assert.ok((await get(catalog)).some(field => field.id === km.id))
await request('POST', catalog, {...definition, name:' kilometer '}, 409)
await put(kmPath, {...km, name:' VERBRAUCH '}, 409)
await put(kmPath, {...km, type:'Money'}, 400)
await put(catalog + '/1', {name:'Neu', type:'Text'}, 400)
await remove(catalog + '/1', 400)
const assignment = {propertyFieldId:km.id, displayOrder:10, isRecommended:true}
await request('POST', types + '/1/property-fields', assignment, 400)
await request('POST', fields, {...assignment, propertyFieldId:-1}, 404)
await create(fields, assignment)
await request('POST', fields, assignment, 409)
await request('POST', childPath + '/property-fields', assignment, 409)
await create(fields, {...assignment, propertyFieldId:ratio.id})
await create(fields, {...assignment, propertyFieldId:time.id})
assert.equal((await get(fields)).length, 3)
await put(kmPath, {...km, name:' Laufleistung '})
await put(kmPath, {...km, name:'Laufleistung'})
assert.equal((await get(kmPath)).name,'Laufleistung')
await remove(kmPath, 409)
const other = await create(types, {name:'Anderer Zweig', parentId:1})
const otherPath = types + '/' + other.id
const otherFields = otherPath + '/property-fields'
await create(otherFields, assignment)
await put(otherFields + '/' + km.id, {displayName:'Tachostand', displayOrder:45, isRecommended:false})
const local = (await get(otherPath)).fields.find(field => field.id === km.id)
assert.equal(local.name,'Tachostand')
assert.equal(local.displayOrder,45)
assert.equal(local.isRecommended,false)
assert.equal(local.isInherited,false)
assert.deepEqual((await get(kmPath + '/document-types')).map(type => type.id).sort(),[parent.id,other.id].sort())
await put(parentPath, {...parent, parentId:other.id}, 409)
const extra = await create(catalog, {type:'Text', name:'Nur im Kind'})
await create(childPath + '/property-fields', {...assignment,propertyFieldId:extra.id})
await request('POST', fields, {...assignment,propertyFieldId:extra.id}, 409)
const ancestor = await create(types, {name:'Neuer Vorfahr', parentId:1})
const ancestorPath = types + '/' + ancestor.id
await create(ancestorPath + '/property-fields', {...assignment,propertyFieldId:extra.id})
await put(parentPath, {...parent, parentId:ancestor.id}, 409)
await remove(ancestorPath + '/property-fields/' + extra.id)
await remove(ancestorPath)
await remove(childPath + '/property-fields/' + extra.id)
await remove(catalog + '/' + extra.id)
const override = childPath + '/property-fields/' + km.id + '/override'
await put(override, {name:'Strecke'}, 404)
await create(override, {name:'Strecke'})
await request('POST', override, {name:'Doppelt'}, 409)
await put(override, {name:'Kilometerstand', isRecommended:false}, 204)
assert.equal((await get(override)).name, 'Kilometerstand')
assert.equal((await get(childPath + '/property-fields/overrides'))[0].id, km.id)
assert.equal((await get(childPath)).fields.find(field => field.id === km.id).name, 'Kilometerstand')
const inherited = (await get(childPath)).fields.find(field => field.id === km.id)
assert.equal(inherited.sourceDocumentTypeId, parent.id)
assert.equal(inherited.isInherited, true)
assert.equal(inherited.hasOverride, true)
assert.equal((await get(parentPath)).fields.find(field => field.id === km.id).name, 'Laufleistung')
assert.equal((await get(fields + '/' + km.id)).displayName, null)
await put(childPath, {...child, parentId:1}, 409)
await remove(fields + '/' + km.id, 409)

const upload = new FormData()
upload.append('file', new Blob(['Test']), 'Beleg.txt')
const {id} = await create('documents', upload)
const path = 'documents/' + id
const imported = await get(path)
const first = await put(path + '/metadata', {...imported, typeId:other.id, values:{[km.id]:'120'}})
const initial = await put(path + '/metadata', {...first, typeId:child.id})
assert.equal(initial.values[km.id], '120')
const data = {...initial, typeId:child.id, categoryIds:[tax.id,car.id], paper:{containerId:folder.id,index:4},
  values:{1:'Test 10%',2:'2026-03-19',[km.id]:'123',[ratio.id]:'5,2',[time.id]:'2026-03-19T13:00:00+01:00'}}
const finish = path + '/update-metadata-and-review'
await request('POST', finish, {...data, paper:{containerId:-1}}, 400)
await request('POST', finish, {...data, categoryIds:[car.id,-1]}, 400)
await request('POST', finish, {...data, values:{[ratio.id]:'NaN'}}, 400)
assert.deepEqual(await get(path), initial)
const saved = await request('POST', finish, data)
assert.equal(saved.reviewed, true)
assert.deepEqual(saved.paper, data.paper)
assert.deepEqual(saved.categoryIds, [car.id,tax.id])
assert.equal(saved.values[ratio.id], '5.2')
assert.equal(saved.values[time.id], '2026-03-19T12:00:00.0000000+00:00')
assert.deepEqual(await get(path), saved)
await put(path + '/metadata', {...data, categoryIds:[]}, 409)
await remove('categories/' + car.id, 409)
await remove(containers + '/' + folder.id, 409)
await remove(otherFields + '/' + km.id)
await remove(otherPath)
assert.equal((await get(path)).values[km.id], '123')
await remove(override)
await remove(fields + '/' + km.id, 409)
const filters = {typeId:parent.id, categoryIds:[car.id,tax.id], reviewed:true, containerId:folder.id,
  text:'TEST 10%', dateFrom:'2026-03-19', dateTo:'2026-03-19', limit:1}
const query = changes => request('POST','documents/query',{...filters,...changes})
assert.equal((await query({}))[0].id, id)
for (const change of [{offset:1},{reviewed:false},{categoryIds:[car.id,-1]},{text:'10_'},{containerId:room.id}])
  assert.deepEqual(await query(change), [])
await request('POST', 'documents/query', {limit:0}, 400)
const legacy = await put(path + '/metadata', {modified:saved.modified,typeId:child.id,values:{}})
assert.deepEqual(legacy.paper, saved.paper)
assert.deepEqual(legacy.categoryIds, saved.categoryIds)
const moved = await put(path + '/metadata', {...legacy,categoryIds:[tax.id],paper:{containerId:room.id}})
assert.deepEqual(await get(path), moved)
assert.deepEqual(moved.categoryIds, [tax.id])
assert.equal(moved.paper.containerId, room.id)
const cleared = await put(path + '/metadata', {...moved,typeId:1,categoryIds:[],paper:{containerId:null}})
assert.equal(cleared.paper, null)
assert.deepEqual(cleared.categoryIds, [])
assert.deepEqual(await get(path), cleared)
for (const field of [km,ratio,time]) {
  await remove(fields + '/' + field.id)
  await remove(catalog + '/' + field.id)
}
await remove(childPath)
await remove(parentPath)
await remove(containers + '/' + folder.id)
await remove(containers + '/' + room.id)
await remove('categories/' + car.id)
await remove('categories/' + tax.id)
await get(childPath, 404)

const competing = ['A', 'B'].map(title => fetch(new URL(path + '/metadata', base), {
  method:'PUT', headers:{'Content-Type':'application/json'},
  body:JSON.stringify({...cleared, values:{1:title}})
}))
const responses = await Promise.all(competing)
assert.deepEqual(responses.map(response => response.status).sort(), [200,409])
assert.deepEqual(await get(path), await responses.find(response => response.ok).json())
console.log('Catalog, document filing and query tests passed')
