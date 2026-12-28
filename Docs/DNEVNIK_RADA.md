# E.T.R.U - dnevnik rada

Ovaj fajl čita Claude Code projekat E.T.R.U pre posla, da zna šta je urađeno van njega (u Claude Duet kanalu „igra-gordan“ i u sesijama iz oblaka), bez pregledanja celog koda. Najnovije je gore. Svaka izmena koja ide u repo dopisuje ovde jedan unos: datum, ko je radio, šta je urađeno, koji fajlovi, šta je ostalo otvoreno.

---

## 2026-12-28 – Obrisan duplikat šalteruše (Claude Duet, sesija iz oblaka)
- Obrisani `Assets/Art/Models/salterusa-3Dmodel.glb` i njegov `.meta`, na Gošin zahtev.
- Razlog: oblik i tekstura su bajt po bajt isti kao `salterusa.glb`; razlikuje se samo Tripo oznaka izvoza u JSON zaglavlju. Ništa u `Assets` nije koristilo GUID obrisanog fajla.
- Scene i `PostOfficeBuilder.cs` i dalje koriste `salterusa.glb`. Slike pogleda `Docs/Design/Modeli/salterusa-*.png` ostaju.
- `Docs/ASSETS.md`: uklonjen red za obrisani fajl (u tabeli sada 15 modela: 8 pešaka, 6 policajaca, policijsko vozilo).

## 2026-12-28 – Modeli pešaka i policije na GitHubu (Goša iz GitHub Desktopa + Claude Duet)
- Lokalni folder `D:\Projekti\etru\E.T.R.U` je sada pravi git repo povezan sa `origin/main` (rezerva starog stanja: `D:\Projekti\etru-copy`). Lokalne izmenjene verzije praćenih fajlova bile su starije od GitHuba, pa je uzeta verzija sa GitHuba (`git restore .`).
- Commit `240cc6a` (Goša): 16 modela u `Assets/Art/Models` (8 pešaka, 6 policajaca, policijsko vozilo, nova `salterusa-3Dmodel.glb`) i 62 slike pogleda u `Docs/Design/Modeli`.
- `Docs/ASSETS.md` dopunjen tim modelima.
- ~~Otvoreno: uporediti `salterusa-3Dmodel.glb` (nova) sa `salterusa.glb` (koju koriste scene) i odlučiti koja ostaje.~~ Rešeno 28. 12.: isti model, duplikat obrisan (vidi unos iznad).
- Otvoreno: modeli pešaka i policije još nisu u scenama.

## 2026-12-28 – .gitignore dopunjen, dodat ovaj dnevnik (Claude Duet, sesija iz oblaka)
- `.gitignore` je već postojao (od 26. 12.); dopunjen standardnim Unity stavkama: `ExportedObj/`, `.gradle/`, `*.pidb`, `*.booproj`, `*.svd`, `*.userprefs`, `*.unityproj`, `*.opendb`, `*.VC.db`, `*.apk`, `*.aab`, `*.app`, `*.unitypackage`, Crashlytics fajlovi, `sysinfo.txt` i slično. Ništa već praćeno nije postalo ignorisano.
- Dodat `Docs/DNEVNIK_RADA.md` (ovaj fajl).
- Ostalo u repou nije dirano.

## 2026-12-28 – Prelazak rada u Claude Duet
- Do obnove nedeljnog limita (četvrtak 31. 12. posle 20h) kod pišu sesije iz oblaka u Claude Duet kanalu i stavljaju ga direktno na `main`. Sesije na Gošinom računaru i Claude Code projekat E.T.R.U se tada ne koriste.
- Pravilo: zgrade, prostorije i nameštaj pravi Claude kodom; Tripo samo za likove.
- Lokalni folder `D:\Projekti\etru\E.T.R.U` nije bio git repo (fajlovi su bili samo kopirani). Odlučeno je da se taj postojeći folder poveže sa repoom komandama (git init, remote, fetch, prebacivanje na `origin/main`), umesto prvog predloga da se repo klonira u novi folder.
- Lokalno (sesija na računaru, 28. 12.), još nije na GitHubu: 8 pešaka, 6 policajaca i policijsko vozilo u `Assets/Art/Models`, 62 slike u `Docs/Design/Modeli`. Stara i nova šalteruša još nisu upoređene.
- Poslednji commit na `main` pre ovog unosa: `8a30156` (28. 12. 01:39 UTC).

## 2026-12-27 – Misija Pošta igriva od poziva do izveštaja (commiti na `main`, autor Claude)
- Čišćenje: prljavština koja se ne vidi se ne broji, posao završava na 99,5 %, svaki mali promašaj se broji, upozorenje za slab pritisak, poklopac i daska počinju spušteni i podižu se tasterom E (`ToiletSettings`), voda se boji od onoga što padne u šolju.
- Misija Pošta: od telefonskog poziva do izveštaja inspektora; scene `Office.unity`, `PostOffice.unity`, `City.unity` u buildu. Scene se ponovo prave iz koda menijem E.T.R.U.
- Ulazak u kombi i vožnja kroz grad (kombi se računa kao parkiran do 8 m od oznake).
- Kancelarija, sala pošte i WC namešteni kodom; grad: kuće, fasade kancelarije i pošte, drveće, ulične svetiljke.
- Šalteruša (lik) i lakše biranje stvari; README ima link na igrivu verziju u pregledaču (itch.io).
- Otvoreno: vidi `Docs/BACKLOG.md` (toalet papir, zvuci, saobraćaj i policija, splav, pab, pozorište).

## 2026-12-26 – Prvi commiti (Claude Duet, sesija iz oblaka)
- Commit `35c820a` na `main`: mape i koncepti kombija u `Docs/Design`, modeli `gordan_flat_v9.glb`, `kombi_v2.glb`, `wc_solja_v1.glb` u `Assets/Art/Models` (teksture ugrađene u .glb), `Docs/ASSETS.md` sa AI alatima po fajlu (na engleskom, zbog žirija).
- Commit `02d77d9`: Unity projekat (Unity 6.3 LTS, URP) u korenu repoa, sa prototipom čišćenja i prvim `.gitignore`; zatim popravka objekata koji su nestajali u web buildu i rad na mlazu, vremenskom limitu i kapljicama.
- Napravljen Claude Code projekat E.T.R.U sa briefom `ETRU_brief.md`.
