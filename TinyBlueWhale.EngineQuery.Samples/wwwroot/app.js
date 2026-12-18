const $ = s => document.querySelector(s)
const escapeText = value => String(value).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;')
const html = escapeText
const tabs = ['Overview','C# source','SQL','Parameters','Results','Metrics']
let catalog, lesson, response, tab=0, expanded=-1, full=false, formatted=false, serial=0, timer, current
const files = new Map()
function highlight(code){
  const pattern = /(\/\/[^\n]*|-- [^\n]*|"(?:\\.|[^"\\])*"|'(?:''|[^'])*'|@\w+|\b(?:SELECT|AS|FROM|ORDER|BY|WHERE|WITH|NOT|SUM|COUNT|ASC|DESC|JOIN|IN|LIKE|AND|ON|OFFSET|LIMIT|GROUP|INNER|LEFT|HAVING|CASE|WHEN|THEN|ELSE|END|OR|OVER|PARTITION|UNION|ALL|DELETE|UPDATE|INSERT|SET|VALUES|INTO|EXISTS|DISTINCT|RETURNING|NULL|new|class|var|using|static|internal|public|override|return|if|true|false|switch|async|await|private|protected|sealed|record|global|int|string|bool|void|double|decimal)\b|\b\d+(?:\.\d+)?\b)/gi
  return code.split(pattern).map((v,i)=>{
    if(i%2===0) return html(v)
    const tag = /^(\/\/|--)/.test(v)?'u':/^["']/.test(v)?'em':/^[@0-9]/.test(v)?'strong':'i'
    return '<'+tag+'>'+html(v)+'</'+tag+'>'
  }).join('')
}
function formatSql(sql){
  return sql.replace(/("(?:[^"]|"")*"|'(?:[^']|'')*'|\[[^\]]*\]|`[^`]*`)|\s+(LEFT JOIN|INNER JOIN|CROSS APPLY|OUTER APPLY|FROM|WHERE|GROUP BY|ORDER BY|HAVING|UNION ALL|UNION|OFFSET|LIMIT|VALUES|SET|RETURNING)\b/gi,
    (whole,quoted,clause)=>quoted || '\n'+clause)
}
function table(head,rows){
  return '<div class="pad"><table><thead><tr>'+head.map(h=>'<th>'+html(h)+'</th>').join('')+'</tr></thead><tbody>'+
    rows.map(row=>'<tr>'+row.map(v=>'<td>'+(v===null?'<kbd>NULL</kbd>':html(typeof v==='object'?JSON.stringify(v):v))+'</td>').join('')+'</tr>').join('')+'</tbody></table></div>'
}
function block(label,code,kind=''){
  return '<div class="line bar">'+html(label)+'<button data-copy>Copy</button></div><pre class="'+kind+'">'+highlight(code)+'</pre>'
}
function menu(){
  let q=$('#find').value.trim().toLowerCase()
  let lessons=catalog.lessons.filter(l=>[l.group,l.id,l.features,l.title].join(' ').toLowerCase().includes(q))
  $('#quantity').textContent=lessons.length+' tutorials · '+catalog.profiles.length+' profiles'
  $('nav').innerHTML=[...new Set(lessons.map(l=>l.group))].map(group=>{
    let items=lessons.filter(l=>l.group===group)
    return '<details '+(q||lesson.group===group?'open':'')+'><summary>'+html(group)+' · '+items.length+'</summary>'+
      items.map(l=>'<button data-item="'+l.id+'" class="'+(lesson===l?'selected':'')+'"><span>'+String(catalog.lessons.indexOf(l)+1).padStart(2,'0')+'</span>'+html(l.title)+'</button>').join('')+'</details>'
  }).join('')
}
function values(){
  return {Profile:$('#profile').value,Filter:$('#filter')?.value!=='false'}
}
function choose(id){
  lesson=catalog.lessons.find(l=>l.id===id)||catalog.lessons[0]
  history.replaceState(null,'','#'+lesson.id)
  $('#title').textContent=lesson.title
  $('#path').textContent=lesson.group+'  /  '+lesson.id+'  ·  '+lesson.features
  $('#note').textContent=lesson.note||(lesson.write?'Inspect the command and bindings. Writes are never executed.':lesson.invalid?'Compare how each implementation handles projections with different column counts. Execution is blocked.':'Compare the original Playground method, the SQL it generates and the rows returned by each implementation.')
  let profile=$('#profile').value
  if(!lesson.profiles.includes(profile)) $('#profile').value=lesson.profiles[0]
  $('#options').innerHTML=lesson.inputs.includes('Filter')
    ? '<label>includeEmailPredicate<select id="filter"><option>true</option><option>false</option></select></label>' : ''
  expanded=-1
  menu()
  compare()
}
function schedule(){
  serial++
  current?.abort()
  clearTimeout(timer)
  $('#run').disabled=true
  response=null
  $('#cards').innerHTML=''
  $('#state').textContent='Updating…'
  timer=setTimeout(()=>compare(),220)
}
async function compare(execute=false){
  clearTimeout(timer)
  const n=++serial
  current?.abort()
  current=new AbortController()
  $('#run').disabled=true
  $('#state').className=''
  $('#state').textContent=execute?'Reading…':'Compiling…'
  $('#feedback').textContent=''
  response=null
  $('#cards').innerHTML=''
  try{
    let req=await fetch('/api/compare/'+lesson.id+'?execute='+execute,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(values()),signal:current.signal})
    if(!req.ok) throw Error(req.status===429?'Busy. Retry shortly.':'Check the selected profile.')
    let data=await req.json()
    if(n!==serial)return
    response=data
    $('#run').disabled=!data.canRun
    $('#state').textContent=data.recorded?'Recorded · equivalent':data.equivalent===true?'Equivalent results':data.equivalent===false?'Different results':!data.supported?'Profile unavailable':execute?'Incomplete run':'SQL preview'
    $('#state').className=data.equivalent===true?'ok':data.equivalent===false||!data.supported||execute?'fail':''
    $('#feedback').textContent=data.dataset+' · '+(data.recorded?'SQL Server fixture · saved rows from three matching reads':!data.supported?'Choose '+lesson.profiles.join(', '):lesson.write||lesson.invalid?'Preview only · execution blocked':!data.configured?'No demo connection configured · equivalence unverified':execute?'Read transaction finished':'Ready to read · equivalence unverified')
    $('#sequence').textContent=lesson.ordered?'Ordered comparison':'Multiset comparison'
    if(execute)tab=4
    draw()
  }catch(e){if(n===serial){$('#state').textContent='Unavailable'; $('#feedback').textContent=e.message}}
}
function params(r){
  const grid=a=>a.length?table(['#','Name','Value','.NET','DbType'],a.map(p=>[p.ordinal,p.name,p.value,p.clr||'unknown',p.db||'unobserved'])):'<div class="pad">No parameters</div>'
  return '<div class="bar">Prepared · '+r.parameters.length+'</div>'+grid(r.parameters)+(r.boundSql?'<div class="bar">Bound by Dapper</div>'+grid(r.bound):'')
}
function metrics(m){
  const r=m.result, ms=v=>v==null?'—':v.toFixed(4)+' ms'
  return table(['Measurement','Value'],[['Query lines',m.queryLines],['Setup lines',m.setupLines],['Combined lines',m.setupLines+m.queryLines],['Construction',ms(r.constructionMs)],['Compilation',ms(r.compilationMs)],['Dapper preparation',ms(r.preparationMs)],['SQL characters',r.sql.length],['Parameters',r.parameters.length],['Reader returned',ms(r.readerMs)],['Fetch + materialize',ms(r.fetchMs)],['Measured total',ms(r.totalMs)]])
}
function draw(){
  $('#tabs').innerHTML=tabs.map((s,i)=>'<button data-tab="'+i+'" class="'+(i===tab?'selected':'')+'">'+s+'</button>').join('')
  for(let [id,on] of [['view',full],['sqlview',formatted]])Array.from($('#'+id).children).forEach((b,i)=>b.classList.toggle('selected',!!i===on))
  if(!response)return
  $('#cards').className=expanded<0?'':'solo'
  $('#cards').innerHTML=response.implementations.map((m,i)=>{
    const r=m.result,show=n=>tab===0||tab===n
    const files=[i===0?lesson.features+'.cs':lesson.id+'Lesson.cs',...m.setup,'TinyBlueWhale.EngineQuery.Samples.csproj','Directory.Packages.props',...catalog.files]
    const source=full?'<div class="pad"><small>Compiled source · choose a file</small><select aria-label="Source file" data-file="'+i+'">'+[...new Set(files)].map(f=>'<option>'+html(f)+'</option>').join('')+'</select><small>'+html(m.setup.join(' · '))+'</small></div><div data-source="'+i+'"></div>':block('C# · '+m.queryLines+' lines',m.query,'source')
    const providers=values().Profile.startsWith('SqlServer')?'Microsoft.Data.SqlClient':values().Profile.startsWith('MySql')?'MySqlConnector':'Npgsql'
    const config=(i===0?'EngineQuery '+values().Profile.replace(/\d+|Default/,'')+' · ':i===2?'SqlKata · ':'')+'Dapper · '+providers
    return '<section class="card '+(expanded>=0&&expanded!==i?'hidden':'')+'"><div class="heading"><div><b>'+r.name+'</b> <small>'+(i===1?'Dapper ':'v')+html(r.version)+' · '+r.mode+'</small></div><button data-expand="'+i+'">'+(expanded===i?'Collapse':'Expand ↗')+'</button></div>'+
    '<div class="bar '+(r.error?'fail':'')+'">'+html(r.state+(r.error?' · '+r.error:''))+'</div>'+
    (show(1)?source:'')+
    (show(2)&&r.sql?block('SQL · '+r.sql.length+' chars',formatted?formatSql(r.sql):r.sql,'sql')+(r.boundSql&&r.boundSql!==r.sql?block('Dapper command',r.boundSql,'sql'):''):'')+
    (show(4)?'<div class="bar">'+(response.recorded?'Saved':'Observed')+' rows · '+((r.state==='Observed'||response.recorded)?r.rows.length:'unverified')+'</div>'+((r.state==='Observed'||response.recorded)?table(r.columns,r.rows):'<div class="pad">No observed result.</div>'):'')+
    (show(3)?params(r):'')+
    (show(5)&&r.state!=='Unavailable'?metrics(m):'')+
    '<div class="pad"><small>'+html(config)+'<br>'+html(values().Profile)+' · '+html(response.dataset)+'</small></div></section>'
  }).join('')
  document.querySelectorAll('[data-file]').forEach(showFile)
}
async function showFile(el){
  const file=el.value, target=el.parentNode.nextElementSibling
  if(!files.has(file))files.set(file,fetch('/api/source/'+encodeURIComponent(file)).then(r=>r.ok?r.text():'Source unavailable'))
  const code=await files.get(file)
  if(el.value===file)target.innerHTML=block(file,code,'source')
}
document.addEventListener('click',async event=>{
  const b=event.target.closest('button')
  if(!b)return
  const d=b.dataset
  if(d.item){choose(d.item);if(innerWidth<=720)document.body.classList.remove('compact')}
  if(d.tab!==undefined){tab=+d.tab;draw()}
  if(d.expand!==undefined){expanded=expanded===+d.expand?-1:+d.expand;draw()}
  if(b.parentNode.id==='view'){full=b===b.parentNode.lastElementChild;tab=tab===0?0:1;draw()}
  if(b.parentNode.id==='sqlview'){formatted=b===b.parentNode.lastElementChild;tab=tab===0?0:2;draw()}
  if(d.copy!==undefined){
    const pre=b.parentNode.nextElementSibling
    try{await navigator.clipboard.writeText(pre.textContent);b.textContent='Copied'}
    catch{const range=document.createRange();range.selectNodeContents(pre);getSelection().removeAllRanges();getSelection().addRange(range);b.textContent='Use Ctrl+C'}
    setTimeout(()=>b.textContent='Copy',1600)
  }
})
document.addEventListener('change',e=>{if(e.target.dataset.file!==undefined)showFile(e.target)})
$('#options').oninput=schedule
$('#profile').onchange=schedule
$('#run').onclick=()=>compare(true)
$('#reset').onclick=()=>choose(lesson.id)
$('#find').oninput=menu
$('#menu').onclick=()=>document.body.classList.toggle('compact')
$('#close').onclick=()=>$('dialog').close()
function dialog(title,body){$('h2').textContent=title;$('article').innerHTML=body;$('dialog').showModal()}
$('#matrix').onclick=()=>dialog('Compatibility · '+lesson.title,table(['Profile','EngineQuery','Raw','SqlKata','Execution','Equality'],catalog.profiles.map(p=>{
  const available=lesson.profiles.includes(p),observed=p===values().Profile&&response?.equivalent!=null
  return [p,available?lesson.invalid?'Guard':'Preview':'Outside gate',available?'Manual':'Not evaluated',available?lesson.kataMode:'Not evaluated',lesson.write||lesson.invalid?'Blocked':observed?(response.recorded?'Recorded':'Observed'):'Unverified',observed?String(response.equivalent):'Unverified']
}))+'<p>Profile gates describe the common preview scope. Server versions and individual SQL functions require live verification. <a href="/coverage">All lessons</a></p>')
$('#guide').onclick=()=>dialog('How comparison works','<p>Each column builds independently. Dapper uses the same connection and serializable read transaction. Comparison checks ordered column names ignoring case, nulls, normalized exact numbers and duplicate rows. Ordering is checked only with a stable outer sort.</p><p>EngineQuery construction includes setup and Build() inside the original validator. Saved rows show the EngineQuery result shared after both alternatives matched. No execution timing is replayed. Compilation includes compiler creation for SqlKata. Preparation measures DynamicParameters.Add. Reader time includes provider binding and initial round trip. Fetch includes remaining network reads and object materialization. Total excludes shared connection and transaction setup. A dash means a phase was not measured. Never use isolated observations as benchmark rankings.</p><p>Line counts include nonblank C# lines except standalone // comments. Setup includes the shared host, setup and execution files plus applicable mapping sources. Full view loads actual embedded files from the build. See the project file and Directory.Packages.props for dependencies.</p><p>Only controlled reads can run. Writes and negative examples remain previews. Database type is shown only when observed on the Dapper command.</p>')
fetch('/api/catalog').then(r=>r.json()).then(data=>{
  catalog=data
  $('#version').textContent='Dapper '+data.dapper
  $('#profile').innerHTML=data.profiles.map(p=>'<option>'+p+'</option>').join('')
  choose(location.hash.slice(1))
}).catch(()=>$('#title').textContent='Cannot load the tutorial catalog')
