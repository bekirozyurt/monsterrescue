const demo=document.querySelector('.demo'),button=demo.querySelector('button'),hint=demo.querySelector('#hint')
const tr=document.documentElement.lang==='tr',initial=hint.textContent,label=button.ariaLabel
button.onclick=()=>{
 const saved=demo.classList.toggle('saved')
 hint.textContent=saved?(tr?'Pip güvende!':'Pip is safe!'):initial
 button.ariaLabel=saved?(tr?'Tekrar oyna':'Play again'):label
 button.dataset.repeat=saved?(tr?'Tekrar oyna':'Play again'):''
}
