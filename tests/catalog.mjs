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
const definition = {type:'Number', name:'Kilometer', displayOrder:10, isRecommended:true}
await request('POST', types + '/1/property-fields', definition, 400)
await request('POST', fields, {...definition, type:'Unknown'}, 400)
const km = await create(fields, definition)
const ratio = await create(fields, {...definition, type:'Float', name:'Verbrauch'})
const time = await create(fields, {...definition, type:'DateTime', name:'Termin'})
assert.equal((await get(fields)).length, 3)
await put(fields + '/' + km.id, {...km, type:'Money'}, 400)
await put(fields + '/' + km.id, {...km, name:'Laufleistung'})
const override = childPath + '/property-fields/' + km.id + '/override'
await put(override, {name:'Strecke'}, 404)
await create(override, {name:'Strecke'})
await request('POST', override, {name:'Doppelt'}, 409)
await put(override, {name:'Kilometerstand', isRecommended:false}, 204)
assert.equal((await get(override)).name, 'Kilometerstand')
assert.equal((await get(childPath + '/property-fields/overrides'))[0].id, km.id)
assert.equal((await get(childPath)).fields.find(field => field.id === km.id).name, 'Kilometerstand')
assert.equal((await get(fields + '/' + km.id)).name, 'Laufleistung')
await put(childPath, {...child, parentId:1}, 409)
await remove(fields + '/' + km.id, 409)

const upload = new FormData()
upload.append('file', new Blob(['Test']), 'Beleg.txt')
const {id} = await create('documents', upload)
const path = 'documents/' + id
const initial = await get(path)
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
for (const field of [km,ratio,time]) await remove(fields + '/' + field.id)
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
