# E.T.R.U - dnevnik rada

Ovaj fajl čita Claude Code projekat E.T.R.U pre posla, da zna šta je urađeno van njega (u Claude Duet kanalu „igra-gordan“ i u sesijama iz oblaka), bez pregledanja celog koda. Najnovije je gore. Svaka izmena koja ide u repo dopisuje ovde jedan unos: datum, ko je radio, šta je urađeno, koji fajlovi, šta je ostalo otvoreno.

---

## 2026-12-29 – Pab je postao moto pab, sa šankerom bajkerom (Claude Duet, sesija iz oblaka)
- Goša: u pabu da bude šanker u stilu bajkera, a pab da se redizajnira u moto pab. Goša je poslao Tripo model šankera (ćelav, seda pletena brada, naočare, kožni prsluk) i 4 slike pogleda.
- Šanker: isti postupak kao ostali likovi (`python Tools/Models/characters.py sanker-bajker-3Dmodel`, dodat u `CHARACTERS`). Original `Tools/Models/characters_source/sanker-bajker-3Dmodel.glb`, gotov `Assets/Art/Models/sanker-bajker-3Dmodel.glb` (718 KB) + `.meta`, slike `Docs/Design/Modeli/sanker-bajker-*.png`. Tripo ga je skalirao po rasponu ruku (0,81 visine), pa `PubBuilder` koristi razmeru 2,25 (oko 1,82 m), a kolajder je visok 1,82. Drugi šanker: samo `BartenderModel` i `BartenderScale` u `PubBuilder`. `debeljko` više nije u pabu.
- Unutra (`Tools/Models/etru_models/pub_room.py` → `pab.glb`): zidovi od cigle iznad tamne drvene oplate, crno-beli šah pod, tamna tavanica sa čeličnim gredama i ventilacionom cevi, šank sa limom „rebrastog“ čelika, hromiranim nitnama i kožnim rubom, crne kožne stolice na hromu, crne industrijske lampe. Novo: motor (kruzer) na postolju iza crvenog konopca uz desni zid, bilijar sa zelenom lampom i držačem štapova (levo napred, umesto prvog stola), sto od bureta za naftu, gume i izmišljene registarske tablice po zidovima, gume sa kacigom pored izlaza, karirana zastava, neon „MOTO PUB“ (crveno/plavo, zadnji zid desno od šanka), neon krigla (levi zid) i neon točak sa krilima (iznad motora), kožna jakna na čiviluku, crna vrata WC-a. Pivo, cooler, telefon, meni i izlaz su na istim mestima.
- Motor je zajednički modul `Tools/Models/etru_models/motorcycle.py` (V-twin, točkovi, rezervoar, sedište, bisage, auspusi), koriste ga i unutrašnjost i grad. `room.wall` dobio opcione `upper` i `edge` (cigla i crna lajsna umesto maltera i tirkizne lajsne; ostale sobe se ne menjaju).
- `PubBuilder`: blokeri za bilijar i postolje motora, sto `Tables` je sada jedan (-2,6/0,35), visoki sto sa dva gosta je pomeren na (2,5/0), bure kod izlaza više ne postoji.
- Spolja (`landmarks.py`, deo „Pub“ u `zgrade.glb`, ceo fajl ponovo napravljen): tamna cigla iznad crnih panela, crni čelični okviri vrata i prozora, crveni neon oko table, crno-crvene tende, gume pored vrata, točak sa neon prstenom na konzoli umesto krigle, pet kruzera parkiranih na trotoaru (levo tri, desno dva, sredina slobodna za put od kombija do vrata). Gornja dva srednja prozora uklonjena da se ne kriju iza table. `town.py`: materijali `TownNeon*` ostaju svetleći (kao staklo i lampe).
- `CityBuilder.BuildPub`: dva kolajdera za motore ispred paba. `StreetBuilder.IsSidewalkFree`: trotoar ispred paba ostaje bez klupa i lampi (9 m).
- Natpis `sign_pub.png` (sada u `Tools/Textures/signs.py`, funkcija `pub()`): „KOD PUNE BEŠIKE / MOTO PUB · THE FULL BLADDER“ sa dva mala nacrtana točka sa krilima. Ime je ostalo staro i privremeno je (zapisano u `BACKLOG.md`). `pub.start.title`: „Moto pab „Kod pune bešike““ / „The Full Bladder biker pub“.
- Unity i kompajler ne postoje u oblaku: C# nije preveden, scene nisu pravljene. Renderi iz Blendera: `etru/design/pab/` u kanalu (skripta `etru/tools/render_pub.py`).
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (pab i grad se menjaju).
- Otvoreno: ime paba; replike šankera su iste kao ranije (možda bajkerski ton); zvuci.

## 2026-12-29 – Pravi šanker na splavu (Claude Duet, sesija iz oblaka)
- Goša je poslao Tripo model šankera za splav (mladić u havajskoj košulji, ChatGPT koncept) sa 4 pogleda.
- Model je prošao isti prolaz kao ostali likovi (`python Tools/Models/characters.py sanker-splav-3Dmodel`: spojeni delovi, normale napolje, fasete, AO upečen u teksturu). Original je u `Tools/Models/characters_source/`, rezultat `Assets/Art/Models/sanker-splav-3Dmodel.glb` (1 jedinica visok, gleda duž +Z), pogledi u `Docs/Design/Modeli/sanker-splav-*.png`, dodat u `CHARACTERS`.
- `RaftBuilder`: šanker iza šanka je sada `sanker-splav` (1,78 m) umesto privremenog `niski-poslovni`. Razgovor i mesto su isti.
- `Docs/ASSETS.md` dopunjen, iz `BACKLOG.md` skinuta stavka o privremenom šankeru.
- Posle Pull-a: **E.T.R.U > 7. Create Raft Scene Only** (ili 1. Create Mission Scenes).

## 2026-12-29 – Splav: niko ne čeka ispred WC-a, priča se samo sa konobarom (Claude Duet, sesija iz oblaka)
- Goša: žena ne stoji ispred WC-a nego „bleji“ na splavu; niko ne spominje WC niti da će neko da uđe; Gordan može da priča samo sa konobarom, ostali gosti nemaju razgovor; žena kad upadne kaže „Šta ćeš ti tu?!“.
- `RaftBuilder`: žena (`mrsava-crvenaHaljina`) stoji uz desnu ogradu i gleda reku (`WomanSpot`), bez razgovora; kad istekne vreme `BargeIn` je i dalje stavlja na vrata WC-a. Konobar iza šanka je jedini sa kim se priča (`use.bartender`, zona za razgovor preko šanka). Model konobara je privremen (`niski-poslovni`) dok ne stigne Gošin Tripo konobar.
- `RaftMission`: polja `bartender` i `bartenderTalk` umesto žene; vrata WC-a odmah puštaju do šolje.
- Tekstovi (`RaftTexts.asset`): obrisani `use.woman` i `raftWoman.1-3`, dijalog `RaftWoman` obrisan; novi `RaftBartender` (`raftBartender.1-3`, bez pominjanja WC-a); `raftEntrance.1` bez žene koja čeka; `raftBargeIn.2` = „Šta ćeš ti tu?!“ / „What are you doing in here?!“, `raftBargeIn.4` = „Profesionalac, kaže... Idem nazad na pivo.“
- Provera: kod preveden (.NET 8 + reference UnityEngine 2021.3 + zamene), 27 testova prolazi. U Unityju nije pokretano.
- Posle Pull-a: **E.T.R.U > 7. Create Raft Scene Only** (ili 1. Create Mission Scenes).
## 2026-12-29 – Pravi prodavac iza pulta štanda (Claude Duet, sesija iz oblaka)
- Goša je poslao Tripo model prodavca hrane (koncept iz ChatGPT-a: krupan brkati čovek sa crvenom kapom i zelenom keceljom) i 4 slike pogleda.
- Model je prošao isti postupak kao ostalih 16 likova (`python Tools/Models/characters.py prodavac-hrane-3Dmodel`: spojeni delovi, normale napolje, fasete, senke upečene u teksturu). Original je u `Tools/Models/characters_source/prodavac-hrane-3Dmodel.glb`, gotov model `Assets/Art/Models/prodavac-hrane-3Dmodel.glb` (714 KB), dodat u `CHARACTERS` u skripti. Slike pogleda: `Docs/Design/Modeli/prodavac-hrane-*.png`.
- `CityBuilder.BuildFoodStand`: iza pulta sada stoji on umesto privremenog mladića u zelenom duksu. Tripo ga je skalirao po rasponu ruku (0,91 jedinice visine), pa je razmera 1,9 (oko 1,73 m). Ime Mića je i dalje privremeno.
- `Docs/ASSETS.md` i `Docs/BACKLOG.md` dopunjeni. Render: `etru/design/stand/prodavac/` u kanalu.
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (grad se menja).

## 2026-12-29 – Meksički štand sa buritom ispred kancelarije (Claude Duet, sesija iz oblaka)
- Goša: posle splava ide štand, pa pozorište, pa UI i meniji. Po planu (brief, tok priče 8–10): jutro u kancelariji, gazdina šolja, Gordan nije stigao da jede, štand ispred kancelarije, za hakaton samo burito sa pasuljem, hrana puni gas za pozorište (pozorište počinje sa 85 %).
- Tok: kad se gazdina šolja očisti, kartica kaže da je gazda zvao za pozorište, a Gordan nije jeo (`bossToilet.end.body` izmenjen). Igra ide u grad na novu deonicu `Journey.Leg.ToTheatre` (umesto povratka na početak igre, `BossToiletMission`). Gordan izlazi iz male kancelarije, kombi je zaključan (`VanRide.IsLocked`) dok ne pojede burito, cilj i marker su iznad štanda. Posle jela: u kombi i vožnja do parkinga pored placa pozorišta na zapadnoj ulici (`CityPlan.TheatreParking`, -72,75/-95), gde se put završava ciljem „pozorište stiže uskoro“ (vrata i scena pozorišta dolaze kasnije, kao nekad kod splava).
- Štand „El Pasulj“ (privremeno ime) stoji desno od male kancelarije gledano sa ulice, na placu iza trotoara kao kiosci, blago okrenut ka vratima kancelarije (`CityPlan.FoodStandFront` 32,5/-71,5, `FoodStandTurn` 25°, novi slobodan plac u `FreeLots`, trotoar ispred bez klupa i kanti). Provereno Python kopijom rasporeda iz `IslandBuilder`/`StreetBuilder` (sa Gordanovom kućom iz e8358fa): novi plac ne pomera nijednu kuću ni drvo.
- Prodavac Mića (privremeno ime): Tripo pešak `mrsavi-visoki-zeleni` (isti model je gost na splavu), stoji iza pulta. E na pult naručuje burito: razgovor (`FoodStandOrder`), plaća 350 din, jede 5 s (ne može da hoda, traka „Gordan jede burito...“), gas raste na 85 %, Gordan kaže repliku (`FoodStandAfter`). Ako nema dovoljno para, Mića daje na veresiju (`FoodStandOnTab`, `givesOnTab`), da se igra ne zaglavi pred pozorištem. Na početku deonice Gordan kaže zašto je gladan (`FoodStandIntro`).
- Kod: novi `Runtime/Food` (`Dish`, `StandRules`, `StandOrder`, `Eating`, `FoodSettings`, `FoodStand`), `UI/FoodHud` + `Assets/UI/FoodHud.uxml/.uss` (ime jela, cena i gas kad gleda pult, jedenje, poruke). `CityDestination` dobio polje `stand` (zaustavljanje peške pre kombija), `CityMission` ga otvara i vodi. `Journey.GasFill` (0–1) nosi gas u sledeću scenu, R vraća stanje sa ulaska; pozorište treba da ga pročita. `StatusHud` pokazuje „Gasovi: X %“ sa zelenom trakom ispod bešike čim gas postoji.
- Brojevi u `Data/Food/FoodSettings.asset`: burito 350 din, gas 0,85, jede se 5 s; pun stomak od 0,97; veresija uključena; 600 din za probu kad se štand pokrene sam. Više jela kasnije: novi red u `dishes` + nova tabla na štandu u istom redosledu.
- Model (bpy 5.3.1, `python Tools/Models/build.py food_stand`): `Tools/Models/etru_models/food_stand.py` → `Assets/Art/Models/meksicki_stand.glb` (deo „Food Stand“): žuti pult sa oslikanim pločicama, drvena ploča, prugasti krov sa nazubljenom ivicom, papirne zastavice, zadnji pult sa ringlom, buritima u foliji i loncem pasulja, police sa teglama, sosovi, salvete, zvonce, kutija za bakšiš, meni na stubu, kaktus u saksiji, plinska boca i ogroman burito na krovu. Natpisi `sign_food_stand.png` („EL PASULJ / BURITO · BURRITO“) i `sign_food_menu.png` (meni sa cenom 350 din), `Tools/Textures/signs.py`; materijali `SignFoodStand`, `SignFoodMenu`.
- Tekstovi SR/EN: nova tabela `Data/Localization/FoodTexts.asset` (u gradu), `status.gas` u `MissionTexts`; dijalozi `FoodStandIntro`, `FoodStandOrder`, `FoodStandOnTab`, `FoodStandAfter`, `TheatreDeparture`, `TheatreArrival`.
- Meni **E.T.R.U > 8. Play Food Stand**: otvara grad i pokreće Play odmah na deonici štanda (kroz `SessionState`, `Journey.TakeLegFromEditor`, samo u editoru).
- Testovi: `FoodStandTests` (7), dopune u `JourneyTests` (gas). Runtime i Editor kod prevedeni sa .NET 8 i UnityEngine 2021.3 referencama + zamenama za Input System, URP i UnityEditor (sa `UNITY_EDITOR`); 34 testa pravila prolaze sa NUnit. U Unityju nije pokretano, scene nisu pravljene u oblaku.
- Renderi iz Blendera: `etru/design/stand/` u kanalu (skripta `etru/tools/render_stand.py`).
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (grad i gazdina scena se menjaju).
- Otvoreno: imena (Mića, El Pasulj) i replike čekaju Gošu; zvuci; scena pozorišta (vrata i scena na deonici „Way To The Theatre“ u `CityBuilder`, čitanje `Journey.GasFill`).

## 2026-12-29 – Gordanova kuća i kružni tok sa blagom aluzijom na Grove Street (Claude Duet, sesija iz oblaka)
- Goša: kružni tok gde je Gordanova kuća treba blago da podseća na Grove Street iz GTA San Andreas, kao easter egg, ne replika; kuća da liči na CJ-evu. Reference (8 slika) su u kanalu, u repo nije ušlo ništa iz njih: sve je napravljeno u kodu, u stilu grada.
- Kuća (deo „Gordan House“): stara drvena kuća na sprat (daske sa tamnim fugama, ponegde svetlija daska), krov na četiri vode od škriljca sa malim krovnim prozorom, garaža levo sa roletnom, zakucan prozor dole levo, zelena ulazna vrata sa krovićem (jedina zelena stvar, to je aluzija), stepenice do trema sa balustradom desno, niska tamna drvena ograda, staza i prilaz garaži, kanta i džak, stara klima i satelitska antena, i stara WC šolja puna cveća u dvorištu. Iza kuće dve palme koje se vide preko krova.
- Ulica oko kružnog toka: četiri bungalova okrenuta ka toku (dva sa tremom na stubovima, dva sa nadstrešnicom za auto), palme oko toka i tri na travi u sredini, osam uličnih lampi po trotoaru toka. Kuća stoji južno od toka (broj 1 na mapi), lice ka toku; plac (229, 60) je već bio slobodan.
- Kod: novi `Editor/HomeStreetBuilder.cs` (sve brojeve rasporeda ima on), poziva ga `IslandBuilder.Build`; `IslandBuilder.BuildHouses` sada čuva i placeve kuće, bungalova i palmi (`HomeStreetBuilder.Lots`), pa obične kuće i drveće ne ulaze tu. `IslandBuilder.GroundHeight` je postao public. Kuća, bungalovi, palme i lampe imaju kolajdere (ograda kao tanki zidovi), put i trotoar toka ostaju slobodni za vožnju. Raspored običnih kuća na kraju severne ulice se menja, jer tu sada stoje bungalovi.
- Model (bpy 5.3.1, `python Tools/Models/build.py home_street`): `Tools/Models/etru_models/home_street.py` → `Assets/Art/Models/kuca_gordan.glb` (delovi „Gordan House“, „Bungalow 1–4“, „Palm Tall“, „Palm Short“). Ishodište kuće je sredina prednje ograde.
- Za sada samo spolja: vrata se ne otvaraju, nema vožnje do kuće ni sobe sa krevetom. Posle splava kartica i dalje kaže da Gordan ide kući da spava i igra ide na jutro pred pozorište (zapisano u `BACKLOG.md`).
- Unity i dotnet ne postoje u oblaku: kod nije preveden ni pokrenut, scene nisu pravljene. Renderi iz Blendera: `etru/design/kuca/` u kanalu.
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (grad je nov).

## 2026-12-29 – Misija na splavu (Claude Duet, sesija iz oblaka)
- Goša: posle paba ide splav; po planu splav → meksički štand → pozorište → UI i meniji. Goša (u toku rada): splav mora biti uz vodu na ivici ostrva, do njega mora voditi put, ne kod kružnog toka (tu će biti Gordanova kuća). Urađeno tako: južna obala, broj 5 na mapi.
- Grad: nova kratka ulica od južnog dela obilaznice do obale (`CityPlan.RaftStreet` x 56, do y -180), parking na njenom kraju (okvir okrenut duž ulice, `BuildParking(..., 90)`), slobodan plac ispred splava. Splav leži u moru, okrenut ka ostrvu, a most se penje do zida obale (`CityPlan.RaftGate`, `RaftOrigin`, `RaftTurn`, računa se iz linije obale). Na kopnu stepenice i luk sa natpisom; E na luk vodi na splav. Put ka splavu više se ne završava ciljem „uskoro“. Raspored kuća na jugu se malo menja zbog nove ulice.
- Tajmer na putu od paba do splava (`Mission/Raft/BladderHold`, `HoldSettings`, `Data/Mission/RaftHold.asset`): 50 s trpi, posle toga bešika curi 5 ml/s, nikad ispod 150 ml. Sat i „Curi! Pobeglo X ml“ su ispod strelice (`RouteHud`), Gordan kaže repliku kad počne da curi (`RaftLeak`). Nema poraza.
- Scena `Raft.unity` (`Editor/RaftBuilder.cs`, `RaftModel.cs`, meni **E.T.R.U > 7. Create Raft Scene Only**, u buildu posle paba): paluba sa šankom, stolovima, dve kabine (ženski WC radi, muški „NE RADI“), konobar i tri gosta (Tripo modeli), obala sa kućama i drvećem u daljini. Ispred ženskog WC-a čeka žena (Tripo `mrsava-crvenaHaljina`): kaže da ulazi kad istekne vreme.
- Čišćenje: isti sistem, sa bešikom koju je doneo (`CleaningJob.usesCarriedBladder`, `CleaningSession.StartWith`). `Data/Cleaning/RaftToiletRules.asset`: 90 s, `endsWhenTimeIsUp: 0`, `latePenalty: 20`. Kad vreme istekne, posao ide dalje (`CleaningRules.endsWhenTimeIsUp`), žena otvara vrata i vrišti (`Mission/Raft/BargeIn`): Gordan okreće glavu ka vratima (druga kamera), replike „AAAA!“, „Šta to radite u ženskom WC-u?!“, „Ne brinite, gospođo, ja sam profesionalac.“, „Žaliću se konobaru!“, ona zalupi vrata i on nastavlja. Za to vreme mlaz se gasi (`CleaningSession.IsInterrupted`). Na ekranu „Žena je upala: -20 poena“ (`UI/BargeInHud`). U zapisniku red „Završeno na vreme“ je precrtan sa -20 (`ScoreRules.latePenalty`, `CleaningScore.LatePenalty`).
- Posle kartice („Drugi posao je gotov“, Gordan ide kući da spava) igra ide na jutro pred pozorište (`BossToilet`), sa punom bešikom posle noći. Gajba nije napravljena. Checkpoint: R u čišćenju kreće od šolje, a sledeća scena pamti stanje sa ulaska (Journey); ponavljanje zbog loše ocene je R na zapisniku i kartici.
- Modeli (bpy 5.3.1, `python Tools/Models/build.py raft raft_toilet`): `splav.glb` (spolja, koristi se u gradu i u sceni), `wc_splav.glb` (ženski WC: roze pločice, daske, brodska lampa, ogledalo sa sijalicama, cveće, pojas za spasavanje, zaboravljena tašna). Natpisi `sign_raft.png` („SPLAV ~ RAFT“, dok splav nema ime), `sign_wc_women.png`, `sign_wc_men.png` (`Tools/Textures/signs.py`), materijali `SignRaft`, `SignWcWomen`, `SignWcMen`. `ToiletRoomBuilder.Build` sada prima ime modela sobe.
- Tekstovi SR/EN: nova tabela `Data/Localization/RaftTexts.asset` (i u gradu); `raftArrival.1` izmenjen, `objective.raftSoon` obrisan; dijalozi `RaftDeparture` (2. replika), `RaftLeak`, `RaftEntrance`, `RaftWoman`, `RaftBargeIn`.
- Testovi: `BladderHoldTests` (5), dopune u `CleaningRulesTests` i `InspectionReportTests`. Runtime i Editor kod prevedeni sa .NET 8 i referencama UnityEngine 2021.3 + zamenama za Input System, URP i UnityEditor; pravila i testovi (27) pokrenuti sa NUnit i prolaze. U Unityju nije pokretano, scene nisu pravljene u oblaku.
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (grad, splav i redosled u buildu su novi).
- Otvoreno: ime splava (`pubCall.3` i natpis), zvuci, gajba, odmeriti vreme na putu i u WC-u kad Goša odigra.

## 2026-12-29 – Igra kreće na engleskom (Claude Duet, sesija iz oblaka)
- Goša: jezik po defaultu da bude engleski, da sudije na itch.io odmah imaju engleski; on menja jezik na L kad mu treba.
- Novi `Localization/LanguageChoice.cs` (običan C#): `Default = English`, `FromSaved(int?)` uzima sačuvani izbor ako postoji i ispravan je, inače engleski; `Next` menja jezik. `Localizer` ga koristi u `Awake` i `Toggle`. Taster L i pamćenje izbora u PlayerPrefs (`etru.language`) ostaju isti, redosled u `Language` enumu nije menjan.
- Test: `LanguageChoiceTests` (4 testa). Unity i kompajler ne postoje u oblaku, pa testovi nisu pokrenuti.
- Napomena: na računaru gde je jezik već bio sačuvan (npr. Gošin PC) igra i dalje otvara sačuvani izbor; jedan pritisak na L vraća engleski. Novi pregledač kreće na engleskom.

## 2026-12-29 – Mala početna kancelarija, velika zgrada na prodaju (Claude Duet, sesija iz oblaka)
- Gošina odluka: gazda ne treba da ima dobar biznis. Velika zgrada kancelarije ostaje na mapi, ali je prazna i na prodaju; Gordan je kupuje u punoj igri kad pravi svoju firmu. Na Gošin pristanak skinut je natpis E.T.R.U i šolja sa krova (i rotaciona svetla), a stavljena tabla „NA PRODAJU / FOR SALE“.
- Nova mala kancelarija (gazdina, gde počinje svaki Gordanov dan): jedna prostorija spolja 5,3 x 5,3 m i 3,2 m visine, kolika je soba unutra (5 x 5 m, 2,6 m) sa zidovima. Bočni prozori spolja su na istom mestu kao unutra (levi i desni, onaj kod Gordanovog stola, zbog cut scena). Ravan krov, vrata u sredini fasade, klima pozadi, oluk.
- Stoji u istoj ulici kao velika zgrada, istočno od nje: `CityPlan.OfficeFront = (26, OfficeStreet + trotoar)`, nova `CityPlan.BigOfficeFront` za veliku zgradu, slobodan plac za malu, trotoar ispred nje bez stvari (`StreetBuilder`). Vožnja do pošte sada kreće ispred male kancelarije (Gordan i kombi stoje tu).
- `landmarks.py`: delovi „Big Office“ (bivši „Office“) i „Small Office“, zastavica `BIG_OFFICE_BOUGHT = False`. `zgrade.glb` ponovo napravljen (bpy 5.3.1).
- Natpisi: `Tools/Textures/signs.py` crta `sign_for_sale.png` i `sign_small_office.png` (privremeni natpis „KANCELARIJA / OFFICE“, jasno označen kao privremen). Materijali `SignForSale`, `SignSmallOffice`. `sign_office.png` i `SignOffice` ostaju za dan kad Gordan kupi zgradu.
- `BACKLOG.md`: Gordanova firma u velikoj zgradi; natpis male kancelarije čeka Gošinu odluku.

## 2026-12-29 – Likovi dobili dubinu: fasete i senke u teksturi (Claude Duet, sesija iz oblaka)
- Goša: Tripo likovi gledani spreda deluju ravno, ne vide se nos i obrazi, slike po kojima su pravljeni su oštrije. Proba na debelom panduru u dve verzije (glatko i fasete), Goša izabrao **fasete na sve**.
- Uzrok: Tripo tekstura ima samo ravne boje bez senki, deo normala je bio izvrnut, a sobe imaju jako ravno ambijentalno svetlo (`RoomLightBuilder`, `AmbientMode.Flat` 0,76), pa se oblik gubi.
- Nova skripta `Tools/Models/characters.py` (bpy 5.3.1): spaja delove, okreće normale napolje, fasetno senčenje (`--smooth` za glatko), peče dva sloja ambient occlusion u originalnu teksturu i blago je izoštrava; boje ostaju Tripo. Originali su u `Tools/Models/characters_source/`, skripta uvek kreće od njih (pokretanje: `python Tools/Models/characters.py [ime ...]`).
- Obrađeno 16 likova u `Assets/Art/Models`: 8 pešaka, 6 pandura, `salterusa`, `gordan_flat_v9`. Policijski auto nije diran. Imena čvorova, materijala, veličina i orijentacija su ista, `.meta` fajlovi nisu menjani, pa scene ostaju povezane. Fajlovi su veći (oko 650 KB po liku, šalteruša 2 MB) jer fasete dupliraju temena.
- Otvoreno: ravno ambijentalno svetlo u sobama nije menjano (moguća ispravka: Trilight ambijent, svetlije odozgo, tamnije odozdo); scene nisu ponovo pravljene ni gledane u Unityju (Unity ne postoji u oblaku).

## 2026-12-28 – Stalni prikaz novca i bešike (Claude Duet, sesija iz oblaka)
- Goša: potreban je stalni indikator za bešiku i za novac.
- Novi `UI/StatusHud.cs` + `Assets/UI/StatusHud.uxml/.uss`: dole levo, uvek na ekranu u svim scenama sa Gordanom (kancelarija, grad peške i u vožnji, pošta, pab, gazdina šolja). Pokazuje novac (`status.money`) i bešiku kao traku i „Bešika: X / 500 ml“ (`status.bladder`), SR/EN. Pravi ga `FirstPersonBuilder.BuildHud`, pa ga svaka scena dobija sama.
- Za vreme čišćenja traka prati bešiku koja se prazni (`CleaningSession`), inače `Journey.BladderMl`. Pošta i gazdina scena prosleđuju svoje čišćenje (`BuildHud(..., cleaning.Session)`).
- `Journey.EnterScene(scene, startBladderMl)`: prva scena igre puni bešiku po `BladderSettings` (500 ml), da prikaz ne pokazuje 0 pre prvog posla. `FirstPersonPlay` dobio polje `bladderSettings`. Pab pokrenut sam i dalje daje 1200 din i praznu bešiku.
- `PubHud` više nema svoj panel za novac i bešiku (to radi `StatusHud`); ostali su cena piva, pijenje, poruke i zvono. Ključevi `pub.money`/`pub.bladderMl` preimenovani u `status.money`/`status.bladder`, `pub.bladder` obrisan.
- Test: `JourneyTests.FirstScene_FillsTheBladder_OnlyOnce`. Kod preveden sa zamenama za Unity, 24 testa prolaze; u Unityju nije pokretano.
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (sve scene dobijaju prikaz).
## 2026-12-28 – Telefon i na Gordanovom stolu (Claude Duet, sesija iz oblaka)
- Goša je pojasnio skicu: gazdin sto ostaje kakav jeste i gde jeste, Gordanov sto je onaj u boji ispred desnog prozora (tako je već urađeno, prozor uz Gordanov sto postoji i bitan je za kasnije snimanje cut scena).
- Na oba stola stoji telefon i zvone istovremeno. `OfficeBuilder.BuildPhones`: „Boss Phone“ na gazdinom stolu i „Gordan Phone“ na Gordanovom, okrenut ka njegovoj stolici. `OfficeMission` sada ima niz `phones`: svi počinju da zvone zajedno, Gordan se javlja na bilo koji, ostali utihnu (`Phone.StopRinging`), a slušalicu spušta onaj na koji se javio.
- Konstantni prikaz bešike i novca radi sesija za pab, ovde nije diran.

## 2026-12-28 – Gazdina šolja uvek otvorena, Gordanov sto ispred prozora (Claude Duet, sesija iz oblaka)
- Gošina pravila: gazdina šolja je uvek otvorena (poklopac nikad spušten), a daska je uvek spuštena. Važi za oba jutra. Novi asset `Data/Cleaning/BossToiletSettings.asset` (lidStartsDown 0, seatStartsDown 1); `ToiletJob` sada nosi i podešavanja šolje, a `CleaningRigBuilder.BuildCleanToilet(ToiletJob.Boss)` u prvom jutru stavlja istu šolju čistu, sa vodom i istim položajem poklopca i daske (zamenio `BuildClosedToilet`). Igrač ne podiže poklopac; dasku može da podigne tasterom E, a mlaz po dasci se računa kao promašaj.
- Raspored po Gošinoj skici (pogled odozgo): gazdin sto ostaje na sredini pozadi, Gordanov sto stoji uz desni zid ispred novog prozora, a njegova stolica između stola i prozora, okrenuta ka sobi. U `office.py`: `WINDOW_RIGHT`, `GORDAN_DESK`, `GORDAN_CHAIR`, `_gordan_desk`, `_gordan_desk_things` (šolja za kafu, radni nalozi, slika kombija), `_chair` prima ime, mesto i okret. Čiviluk premešten u levi prednji ugao, aparat za vodu u desni prednji ugao, mapa grada na levi zid. `room.py`: `right_window` i zajednički `side_window` (ostale sobe se ne menjaju).
- `OfficeBuilder`: nevidljivi desni zid sa otvorom za prozor, blokeri za Gordanov sto i stolicu, novi položaji čiviluka i aparata. Sto je kraći od skice (1,4 m), da Gordan može da prođe između dva stola do šolje. Šolja nije pomerena.
- `kancelarija.glb` ponovo napravljen (bpy 5.3.1).
- Telefon je i dalje na gazdinom stolu.

## 2026-12-28 – Pab „Kod pune bešike“: pivo, plata, poziv šefa i put ka splavu (Claude Duet, sesija iz oblaka)
- Goša: posle pošte ide pab. Pet piva (svetlo, flaširano, točeno, pšenično, tamno), svako puni bešiku drugačije; skuplje puni više po turi, pa je Gordan brže gotov. Novac se zarađuje čišćenjem. Bešika 500 ml.
- Goša (poziv šefa): posle prvog piva zvoni telefon, nasumično Gordanov mobilni ili fiksni u pabu (`PubSettings.mobileChance` 0,5). Mobilni: „Gde si ti? Što nisi u kancelariji?“; fiksni: „Znao sam da si u pabu kad nisi u kancu.“ Gordan: svratio je da napuni bešiku, tek je završio u pošti. Šef: „Ne zanima me. Odmah da si pošao na splav [IME SPLAVA].“ Zatim Gordan kaže nešto konobaru. Poziv otvara izlaz i cilj ka splavu. Svrha: igrač vidi da je Gordan razočaran šefom, ali voli posao.
- Privremeni tekstovi za zamenu (u `Data/Localization/MissionTexts.asset`): `pubCall.3` sadrži `[IME SPLAVA]` / `[RAFT NAME]`; `pubCall.4` (Gordan konobaru) je označen `[PRIVREMENO]` / `[TEMPORARY]`, predlog: „Da ne volim ovaj posao, odavno bih mu dao otkaz.“
- Modeli (bpy 5.3.1, `python Tools/Models/build.py pub_room landmarks`): novi `Art/Models/pab.glb` (šank sa 4 slavine i frižiderom za flaše, polu-vrata na krajevima šanka, polica sa flašama i ogledalom, tabla sa cenama, barske stolice, 2 okrugla stola, visoki sto, pikado, burad, grede, zatvorena vrata WC-a); `zgrade.glb` dobio deo „Pub“ (zelena drvena fasada, topli izlozi, tende, burad, okačena krigla). Skripta `Tools/Models/etru_models/pub_room.py`, pab u `landmarks.py`. Natpis `Art/Textures/sign_pub.png` + `Materials/SignPub.mat`.
- Scena `Pub.unity` (`Editor/PubBuilder.cs`, meni **E.T.R.U > 6. Create Pub Scene Only**, u buildu posle pošte). Konobar je Tripo `debeljko`, gosti `deda` i `zena-kovrdzava`. E na slavinu ili frižider kupuje i pije pivo (3,5 s, bešika se puni postepeno), E na konobara je razgovor, E na telefon ili na „javi se na mobilni“ je poziv.
- Kod: `Runtime/Pub` (`Beer`, `BarRules`, `Drinking`, `OrderResult`, `PubSettings`, `PubMission`), `Runtime/Money/Wallet`, `Mission/Journey` (novac, bešika i deo puta između scena; R vraća stanje sa ulaska u scenu), `Mission/Report/WageRules` (plata po oceni: 400 / 900 / 1400 din), `UI/PubHud` (novac, bešika sa crtom „spremno“, cena piva u pogledu, poruke, zvono). `Bladder.Add`, `Van.PlaceAt`, `Phone.Pattern`, `FirstPersonPlay.HintUsed`.
- Plata: `CleaningJob` posle zapisnika isplaćuje platu (`ReportSettings.wages`) i pamti bešiku; zapisnik pokazuje „Isplata: X din“. Gazdina šolja ne plaća ništa (`isPaid: false`), pa tamo piše 0 din.
- Grad: jedna scena za sve delove puta (`Mission/CityDestination`): kancelarija → pošta, pošta → pab, pab → splav. `CityMission` na početku stavlja Gordana i kombi ispred mesta odakle dolazi. Pab stoji na svom placu (`CityPlan.PubFront`, 107/8,5). Put ka splavu vodi do parkinga na južnom delu prstena (`CityPlan.RaftParking`) i završava se ciljem „splav stiže uskoro“; dodat prazan plac za silazak do vode (56/-152), pa se raspored nekih kuća na jugu menja.
- Pošta posle kartice sada vodi u grad ka pabu, a ne nazad u kancelariju (`end.body` izmenjen).
- Brojevi u `Data/Pub/PubSettings.asset` (cene 200/250/300/380/450 din, punjenje 90/110/140/180/230 ml, spremno od 80 %, puno od 97 %, poziv posle 1 piva i 2,5 s, test novac 1200 din kad se pab pokrene sam). Dijalozi: `PubDeparture`, `PubArrival`, `PubEntrance`, `PubBartender`, `PubCallMobile`, `PubCallLandline`, `RaftDeparture`, `RaftArrival`.
- Testovi: `WalletTests`, `PubTests`, `JourneyTests`, dopune u `BladderTests` i `InspectionReportTests`. Unity ovde ne postoji: kod je preveden sa .NET 8 i zamenama za Unity API, a pravila i testovi (23) su pokrenuti sa NUnit; scene nisu pravljene u oblaku.
- Spojeno sa izmenom „gazdina šolja“ iz druge niti (iste večeri): meni 5 je njihov (Play Morning Before Theatre), pab je meni 6.
- Posle Pull-a: **E.T.R.U > 1. Create Mission Scenes** (grad i pab su novi; kancelarija, pošta i gazdina scena zbog izmene iz druge niti).
- Otvoreno: ime splava i Gordanova rečenica konobaru; čaša u ruci dok pije; zvuci; sam splav (koristi `Journey.BladderMl`).
- Goša (priča za punu igru, samo zapisano u `Docs/BACKLOG.md`): posle 3–5 misija Gordan dobija priliku da pokrene svoju firmu za čišćenje WC šolja, jer je nezadovoljan; gazda mnogo sere u kancelariji i nikad ne čisti. Prljavu šolju zatiče sutradan pre 3. nivoa; kad daje otkaz, zatiče gazdu na šolji; šolja je u samoj kancelariji.

## 2026-12-28 – Gazdina prljava šolja u kancelariji, jutro pred pozorište (Claude Duet, sesija iz oblaka)
- Gošina odluka: u demo ulazi jutro pred 3. nivo (pozorište), kad Gordan u kancelariji zatiče gazdinu prljavu šolju. Šolja stoji u samoj kancelariji, bez posebne prostorije. Scena otkaza (gazda zatečen na šolji) je za punu igru, nije pravljena.
- Model `kancelarija.glb` ponovo napravljen (`python Tools/Models/build.py office`, bpy 5.3.1): slobodno mesto uz zadnji zid desno od stola (`TOILET = (1.2, 1.95)` u `office.py`), kanta premeštena pored šolje (`BIN`), šolja upečena u svetlo zbog senke. Pomoćna funkcija `toilet_for_light` prebačena iz `toilet_room.py` u `props.py` (pošta se ne menja).
- `OfficeBuilder`: cela kancelarija je pomerena tako da šolja stoji u ishodištu, gde je igra čišćenja očekuje (odvod, šarka i mrlje su u svetskim koordinatama). Blokeri nameštaja su na sloju Ignore Raycast, pa mlaz pogađa sam nameštaj, a ne nevidljive kutije. Dodat bloker za šolju.
- Prvo jutro (`Office.unity`): šolja je čista i poklopljena, bez igre čišćenja, pa misija Pošta radi kao do sada.
- Nova scena `BossToilet.unity` (`OfficeBuilder.BuildBossToilet`, u buildu posle pošte): Gordan ulazi na vrata, replike `BossToiletArrival`, zadatak „očisti gazdinu šolju“, isti sistem čišćenja i zapisnik inspektora. Promašaji po podu, zidovima, stolici, kutijama, kanti, stolu i tepihu se računaju kao pločice.
- Težina u assetima: `Data/Cleaning/BossToiletRules.asset` (150 s), `Data/Cleaning/CrustyStain.asset` (tvrđe i tamnije mrlje). Raspored mrlja u `Editor/ToiletJob.cs` (pošta 3, gazda 5). Tekstovi SR/EN u novoj tabeli `Data/Localization/BossToiletTexts.asset`.
- Arhitektura: tok posla čišćenja (prilaz šolji, čišćenje, zapisnik, kartica) izdvojen iz `PostOfficeMission` u `CleaningJob`, koji koriste i pošta i gazdina šolja. `InspectionReportView` sada čita `CleaningJob`. `PostOfficeStart` zamenjen sa `Core/RestartPoint` (R posle prilaza šolji kreće od šolje u bilo kojoj sceni; `GameScenes.Continue` ga briše). Test `RestartPointTests`.
- Ulaz u to jutro: `GameScenes.BossToilet`. Kad budu gotovi splav i gajba, nivo pre pozorišta zove `GameScenes.Continue(GameScenes.BossToilet, ...)`, a `BossToiletMission` umesto povratka na početak igre učitava pozorište (jedan red, označen komentarom). Do tada: meni **E.T.R.U > 5. Play Morning Before Theatre** otvara scenu i pokreće Play.
- Posle Pull-a treba pokrenuti **E.T.R.U > 1. Create Mission Scenes** (kancelarija i pošta se menjaju, a gazdina scena je nova). Scene nisu pravljene u oblaku, jer tamo nema Unityja; kod nije kompajliran ovde.
- Otvoreno: ubaciti jutro u redosled misija kad postoje splav i pozorište; odmeriti težinu (mrlje i vreme) kad Goša odigra.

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
