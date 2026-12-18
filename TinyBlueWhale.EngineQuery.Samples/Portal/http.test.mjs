// Run against the local Samples host. Never request execution for a valid read.
import assert from 'node:assert/strict'
import test from 'node:test'

const origin = 'http://127.0.0.1:5196'
const get = path => fetch(origin + path)
const post = (id, input, run = false) => fetch(origin + '/api/compare/' + id + '?execute=' + run, {
  method: 'POST', headers: {'Content-Type':'application/json'}, body:JSON.stringify(input)
})

test('Linked source, SQL, parameters, recorded results and read guards', async () => {
  for (const path of ['/','/app.js','/site.css','/coverage','/api/source/Program.cs'])
    assert.equal((await get(path)).status,200,path)
  assert.equal((await get('/api/source/appsettings.json')).status,404)
  const {lessons,profiles}=await (await get('/api/catalog')).json()
  assert.equal(new Set(lessons.map(l=>l.id)).size,98)
  assert.equal((await post('BasicSelect',{profile:'unknown'})).status,400)
  for(const lesson of lessons){
    const original=await (await get('/api/source/'+lesson.features+'.cs')).text()
    for(const profile of profiles){
      const preview=await post(lesson.id,{profile})
      assert.equal(preview.status,200,lesson.id)
      const data=await preview.json()
      const [engine,raw,kata]=data.implementations
      assert.ok(original.replace(/\s+/g,' ').includes(engine.query.replace(/\s+/g,' ')),lesson.id)
      assert.match(raw.query,/Statement BuildRawSql/)
      assert.match(kata.query,/Query BuildSqlKataQuery/)
      const blocked=lesson.write||lesson.invalid
      assert.equal(data.recorded,!blocked&&profile==='SqlServer2012',lesson.id)
      for(const impl of data.implementations){
        const r=impl.result
        assert.ok(Array.isArray(r.parameters))
        if(lesson.invalid&&impl===engine) assert.equal(r.state,'Rejected')
        else assert.ok(r.sql.length,lesson.id)
        if(data.recorded){
          assert.equal(r.state,'Recorded')
          assert.equal(data.equivalent,true)
          assert.ok(r.columns.length)
          assert.ok(r.rows.every(row=>row.length===r.columns.length))
        }
      }
      if(blocked) assert.equal((await post(lesson.id,{profile},true)).status,400)
    }
  }
})
test('Seed cases', async ()=>{
  async function rows(id,filter=true){
    return (await (await post(id,{profile:'SqlServer2012',filter})).json()).implementations[0].result.rows
  }
  const users=await rows('BasicSelect')
  assert.equal(users.length,32)
  assert.ok(users.some(row=>row[1]===null))
  assert.equal((await rows('ConditionalOr')).length,2)
  assert.equal((await rows('ConditionalOr',false)).length,1)
  for(const id of ['LogicalExpression','WhereComputedExpression']) assert.deepEqual(await rows(id),[])
})
