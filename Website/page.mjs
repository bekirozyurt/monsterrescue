export function page(lang){
 const tr=lang==='tr', t=(a,b)=>tr?a:b
 const help='/support/#'+lang,privacy='/privacy/#privacy-'+lang
 const headline=t('Canavar Limanı','Harbor Puzzles')
 const intro=t('Pip ve arkadaşlarını iskeleye indir. Mercan Koyu’ndan Yıldız Limanı’na uzanan 12 adada 240 kurtarma bulmacası seni bekliyor.','Bring Pip and friends safely to the dock. Explore 12 islands and solve 240 rescue puzzles from Coral Cove to Star Harbor.')
 return `<!doctype html><html lang="${lang}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
 <title>Monster Rescue · ${headline}</title><meta name="description" content="${intro}"><meta name="theme-color" content="#0759b2">
 <meta property="og:image" content="https://monsterrescue.kirbay.com/HarborIcon.webp">
 <link rel="icon" href="/icon.png"><link rel="stylesheet" href="/site.css"><script src="/site.js" defer></script></head>
 <body><div class="sky"><header><a class="brand" href="/${lang}/"><img src="/icon.png" width="50" height="50" alt="">Monster Rescue</a>
 <nav><a href="${help}">${t('Destek','Support')}</a><a class="lang" href="/${tr?'en':'tr'}/">${t('English','Türkçe')}</a></nav></header>
 <main class="hero"><div class="intro"><h1>MONSTER<br><span>RESCUE</span></h1>
 <h2>${headline}</h2><p>${intro}</p><a class="cta" href="#play">${t('İlk hamleni yap','Try your first move')} ↓</a>
 <small>${t('Yakında App Store ve Google Play’de','Coming soon to the App Store and Google Play')}</small></div>
 <div class="scene" aria-hidden="true"><img class="isle" src="/Shore.webp" alt=""><img class="frost" src="/HarborIcon.webp" alt=""><img class="pip" src="/Pip.webp" alt=""><img class="sprout" src="/Frost.webp" alt=""><b>✦</b><b>✦</b><b>✦</b></div></main></div>
 <section id="play"><div class="demo"><img class="pet" src="/Pip.webp" alt="Pip"><button type="button" aria-label="${t('Kalpleri patlat','Pop the hearts')}">${'<img src="/Tile0.webp" alt="">'.repeat(3)}</button>
 <img class="jetty" src="/Jetty.webp" alt=""><div aria-live="polite" id="hint">${t('Kalplere dokun','Tap the hearts')}</div></div>
 <div class="guide"><strong>${t('NASIL OYNANIR?','HOW TO PLAY')}</strong>
 <h2>${t('Pip’i kurtar','Rescue Pip')}</h2><p>${t('Pip’in altındaki kalplere dokun. Aynı renkteki komşu bloklar patlayınca Pip iskeleye iner.','Tap the hearts below Pip. Adjacent blocks of the same color pop together and Pip drops onto the dock.')}</p>
 <p>${t('Bir bloğu yana, yukarı veya aşağı kaydırarak da eşleştirebilirsin. En az altı bloğu birlikte patlatırsan can simidi kazanırsın. Onu tek kalmış bir bloğu kaldırmak için kullan.','You can also slide a block sideways, up or down to make a match. Pop six or more blocks together to earn a lifebuoy. Use it to clear a single block.')}</p></div></section>
 <section class="cast"><h2>${t('Kurtarma ekibi','Meet the crew')}</h2><div>${['Pip','Miso','Sprout','Frost','Ember','Boo'].map(name=>`<figure><img loading="lazy" src="/${name}.webp" alt=""><figcaption>${name}</figcaption></figure>`).join('')}</div></section>
 <footer><span>© 2026 Fırat Kırbay</span><a href="${help}">${t('Destek','Support')}</a><a href="${privacy}">${t('Gizlilik','Privacy')}</a><a href="/credits.txt">${t('Künye','Credits')}</a></footer></body></html>`
}
