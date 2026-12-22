# Bedrock and the 14 Bravais lattices: what the real minerals say

*Research date: 2026-12-22. Scope: the overlap between the nine bedrocks of the generator (`Bedrock`, [map-generation.md](../map-generation.md) section 14.1 and Appendices D and F) and the 14 Bravais lattices of the proposal [bravais-lattice.md](../plans/bravais-lattice.md), which nothing links today. For every mineral that builds a bedrock or is won from it: its space group, the lattice that follows, and where it occurs. Also a check of the 14 gem names of the proposal. Nothing here is decided.*

## 1. The answer

**The overlap is real but many-to-many, so a bedrock does not decide a lattice.** Of the 126 pairs of a bedrock and a lattice, 117 are filled by at least one real mineral, and every bedrock holds 12 to 14 of the 14 lattices. By bulk the picture is the opposite, and just as unhelpful: nearly all common rock is feldspar, quartz, mica, amphibole, pyroxene, clay and carbonate, which use only five lattices (aP, mC, hP, hR, oP). Granite, shield, sandstone, shale and loose cover all come out as the same three (aP, mC, hP).

What discriminates is a few **marker minerals**, not the lattices as such:

- **oI** is close to a true marker: hemimorphite, in weathered zinc ore, in effect only the carbonate platform.
- **oF** points to young volcanic rock (sulfur), to flood basalt (natrolite in the gas cavities) or to a dry playa (thenardite).
- **oP** builds the rock only in the ophiolite (olivine and enstatite), and **hR** only in the carbonate platform and in the marble of the fold belt (calcite, dolomite).
- The other ten lattices say little about the bedrock, although some of their minerals do: cassiterite (tP) means granite, rock salt (cF) a clastic basin, garnet (cI) mostly a fold belt.

All 14 gem names of the proposal have the right lattice. One does not fit as a gem: **gallium** is not a mineral, and cordierite (gem name iolite) or anhydrite would carry oC with a real rock behind it (section 6).

| Bedrock | aP | mP | mC | oP | oC | oI | oF | tP | tI | hR | hP | cP | cI | cF |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| `shield` | ●●● | ●● | ●●● | ●● | ●● | · | ● | ●● | ●● | ●● | ●●● | ●● | ●● | ●● |
| `foldBelt` | ●● | ●● | ●●● | ●● | ●● | ● | ● | ●● | ●● | ●●● ◆ | ●●● | ●● | ●● | ●● |
| `granite` | ●●● | ●● | ●●● | ● | ● | · | ● | ●● | ●● | ●● | ●●● | ●● | ●● | ●● |
| `volcanic` | ●●● | ●● | ●●● | ●● | ●● | ● | ●● ◆ | ●● | ●● | ●● | ●● | ●● | ●● | ●● |
| `basalt` | ●●● | ●● | ●●● | ●● | ● | · | ●● ◆ | ●● | ● | ●● | ●● | ●● | ●● | ●● |
| `ophiolite` | ●●● | ● | ●●● | ●●● ◆ | ● | · | · | ● | ●● | ●● | ●●● | ●● | ● | ●● |
| `carbonate` | ●● | ●● | ●● | ●● | ● | ●● ◆ | · | ● | ●● | ●●● ◆ | ●●● | ●● | ●● | ●● |
| `clastic` | ●●● | ●● | ●●● | ●● | ●● | · | ● | ● | ●● | ●● | ●●● | ●● | ● | ●● |
| `alluvium` | ●●● | ●● | ●●● | ●● | ● | · | ●● ◆ | ●● | ●● | ●● | ●●● | · | ● | ●● |

| Sign | Strength | Taken from the strongest row in section 4 |
|---|---|---|
| ●●● | Builds the rock | Role *rock-forming*: a main mineral of a stone the bedrock gives |
| ●● | Common | Role *ore* (the main mineral of a metal, salt or reagent the bedrock gives) or *accessory* (a usual accessory, vein, cavity or weathering mineral) |
| ● | Rare | Role *gem* or *rare*: real, but small or local |
| · | None found | No row. This says that none of the 133 rows is there, not that such a mineral cannot exist |
| ◆ | Points to this bedrock | The lattice is ●● or more in at most three bedrocks, or is ●●● in at most two and this is one of them |

A filled cell counts presence, not volume: ●● for gold is a few grams in a tonne, ●● for ilmenite in basalt is a few percent of the rock. Only ●●● is a statement about bulk.

## 2. How to read the note

- **The lattice is derived here, not copied.** It follows from the space group: the crystal family from the number (1–2 a, 3–15 m, 16–74 o, 75–142 t, 143–194 h, 195–230 c), the centring from the first letter. For a triclinic group every setting is aP, so the C-1 of the feldspars is aP. For a monoclinic group A, C, I and F are one lattice, mC. For an orthorhombic group A, B and C are one, oC. For the hexagonal family only a symbol that begins with R is hR.
- **Symbols.** The 14 symbols and the families are those of the IUCr nomenclature report [`IUCR85`]. It writes mS and oS where the proposal writes mC and oC: S does not favour one setting. Its hR is the same lattice whether it is described on rhombohedral or on hexagonal axes. International Tables lists the same 14 [`ITA`].
- **Space groups** are from the Handbook of Mineralogy (`HoM`, a PDF per mineral) or from a published structure in the Crystallography Open Database (`COD`, by entry number). Non-standard settings are kept as the source writes them, with the standard one in brackets. An overbar is written as a minus (`P-1`). A row for a series or a group gives the space group of its named members.
- **Where a mineral occurs** is from the "Occurrence" field of the same HoM sheet and, for ores, from the USGS deposit models (`M` + number, as in [patch-resources.md](patch-resources.md)).
- **My judgement, not sourced:** the translation of an occurrence into one of the nine bedrocks, and the role. A weathering mineral is placed where its parent ore is. Deposits the repo gives without a bedrock condition (bog iron, laterite, playa and sea salt, soda, saltpetre, borax, placers) are placed on `alluvium`, where they lie, although the rule can put them on any bedrock.
- **[unverified]** marks what no opened source supports. **[partially verified]** marks what was read only as an abstract or a search-index copy.

## 3. What the bulk of the rock is made of

These numbers are why most bedrocks do not discriminate.

| Rock | Main minerals, percent | Lattices of the bulk | Source |
|---|---|---|---|
| Average igneous rock | feldspar 59.5, hornblende and pyroxene 16.8, quartz 12.0, mica 3.8 | aP and mC, hP, some oP | `B770` p. 33 |
| Granite | quartz 20–60 of quartz + feldspar, the rest feldspar; mica or amphibole besides | hP, aP, mC | `BGS-GN` |
| Flood basalt (Steens, Oregon) | plagioclase 60, augite 20, olivine 8–10, Fe-Ti oxides 8 | aP, mC, oP, then cF and hR | `OF98` p. 6 |
| Average sandstone | quartz 66.8, feldspar 11.5, carbonate 11.1, clay 6.6 | hP, aP and mC, hR | `B770` p. 33 |
| Average shale | feldspar 30.0, clay 25.0, quartz 22.3, carbonate 5.7, limonite 5.6 | aP and mC, hP, hR, oP | `B770` p. 33 |
| Average limestone | calcium carbonate 76 | hR | `B770` p. 33 |
| Peridotite of an ophiolite | olivine and enstatite, with chromite and little clinopyroxene | oP | `OF12` |

The averages of `B770` date from 1924 and count some sericite as feldspar, as its own footnote says. The conclusion does not depend on the exact figures.

## 4. The minerals

133 rows. Roles: *rock-forming*, *ore* (also salts and reagents), *accessory*, *gem*, *rare*, as in the legend of section 1.

**Rock-forming silicates, silica and carbonates**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Quartz (rock crystal, amethyst, agate, flint, chert, whetstone, glass sand) | SiO₂ | P3₁21 or P3₂21 (152) | hP | rock-forming: shield, foldBelt, granite, carbonate, clastic, alluvium; accessory: volcanic, basalt; rare: ophiolite | [HoM quartz](https://www.handbookofmineralogy.org/pdfs/quartz.pdf); M27c, M28b |
| Moganite (intergrown in agate and flint) | SiO₂ | I2/a (= C2/c) (15) | mC | accessory: basalt, carbonate; rare: volcanic | [COD 9002648](https://www.crystallography.net/cod/9002648.html); HP92 |
| Plagioclase (albite to anorthite) | NaAlSi₃O₈–CaAl₂Si₂O₈ | C-1 and P-1 (2) | aP | rock-forming: shield, granite, volcanic, basalt, ophiolite; accessory: foldBelt, clastic, alluvium | [HoM albite](https://www.handbookofmineralogy.org/pdfs/albite.pdf), [HoM andesine](https://www.handbookofmineralogy.org/pdfs/andesine.pdf), [HoM labradorite](https://www.handbookofmineralogy.org/pdfs/labradorite.pdf); M24a |
| Microcline | KAlSi₃O₈ | C-1 (2) | aP | rock-forming: shield, granite; accessory: foldBelt, clastic, alluvium | [HoM microcline](https://www.handbookofmineralogy.org/pdfs/microcline.pdf) |
| Orthoclase (with adularia) | KAlSi₃O₈ | C2/m (12) | mC | rock-forming: shield, granite; accessory: volcanic, clastic, alluvium; rare: basalt | [HoM orthoclase](https://www.handbookofmineralogy.org/pdfs/orthoclase.pdf); M17, M25c |
| Sanidine | (K,Na)(Al,Si)₄O₈ | C2/m (12) | mC | accessory: volcanic | [HoM sanidine](https://www.handbookofmineralogy.org/pdfs/sanidine.pdf) |
| Biotite | K(Mg,Fe)₃(Al,Fe)Si₃O₁₀(OH,F)₂ | C2/m (12) | mC | rock-forming: shield, foldBelt; accessory: granite, volcanic; rare: basalt, clastic | [HoM biotite](https://www.handbookofmineralogy.org/pdfs/biotite.pdf); M17 |
| Muscovite | KAl₃Si₃O₁₀(OH)₂ | C2/c (15) | mC | rock-forming: foldBelt; accessory: shield, granite, clastic | [HoM muscovite](https://www.handbookofmineralogy.org/pdfs/muscovite.pdf) |
| Phlogopite | KMg₃AlSi₃O₁₀(OH)₂ | C2/m (12) | mC | rare: shield, ophiolite, carbonate | [HoM phlogopite](https://www.handbookofmineralogy.org/pdfs/phlogopite.pdf) |
| Clinochlore (chlorite) | (Mg,Fe)₅Al₂Si₃O₁₀(OH)₈ | C2/m (12) | mC | rock-forming: foldBelt; accessory: volcanic, ophiolite, clastic; rare: granite | [HoM clinochlore](https://www.handbookofmineralogy.org/pdfs/clinochlore.pdf); M25c, M15c |
| Illite | K₀.₆₅Al₂.₆₅Si₃.₃₅O₁₀(OH)₂ | C2/m (12) | mC | rock-forming: clastic, alluvium | [COD 9013718](https://www.crystallography.net/cod/9013718.html); PP391C |
| Montmorillonite | (Na,Ca)₀.₃(Al,Mg)₂Si₄O₁₀(OH)₂·nH₂O | C2/m (12) | mC | accessory: volcanic, clastic, alluvium | [HoM montmorillonite](https://www.handbookofmineralogy.org/pdfs/montmorillonite.pdf); PP391C, M25e |
| Kaolinite (kaolin, clay) | Al₂Si₂O₅(OH)₄ | P1 (HoM); C1 (COD) (1) | aP | rock-forming: clastic, alluvium; ore: shield, granite; accessory: volcanic | [HoM kaolinite](https://www.handbookofmineralogy.org/pdfs/kaolinite.pdf), [COD 9009230](https://www.crystallography.net/cod/9009230.html); M25e |
| Hornblende | Ca₂(Mg,Fe)₄Al(Si₇Al)O₂₂(OH)₂ | C2/m (12) | mC | rock-forming: shield; accessory: foldBelt, granite, volcanic | [HoM magnesiohornblende](https://www.handbookofmineralogy.org/pdfs/magnesiohornblende.pdf), [HoM ferrohornblende](https://www.handbookofmineralogy.org/pdfs/ferrohornblende.pdf) |
| Tremolite–actinolite (nephrite jade) | Ca₂(Mg,Fe)₅Si₈O₂₂(OH)₂ | C2/m (12) | mC | accessory: foldBelt; gem: ophiolite; rare: carbonate | [HoM tremolite](https://www.handbookofmineralogy.org/pdfs/tremolite.pdf), [HoM actinolite](https://www.handbookofmineralogy.org/pdfs/actinolite.pdf); M8d |
| Glaucophane | Na₂(Mg,Fe)₃Al₂Si₈O₂₂(OH)₂ | C2/m (12) | mC | rare: foldBelt, ophiolite | [HoM glaucophane](https://www.handbookofmineralogy.org/pdfs/glaucophane.pdf) |
| Grunerite | Fe₇Si₈O₂₂(OH)₂ | C2/m (12) | mC | accessory: shield | [HoM grunerite](https://www.handbookofmineralogy.org/pdfs/grunerite.pdf) |
| Minnesotaite | Fe₃Si₄O₁₀(OH)₂ | P-1 (2) | aP | accessory: shield | [HoM minnesotaite](https://www.handbookofmineralogy.org/pdfs/minnesotaite.pdf) |
| Augite | (Ca,Na)(Mg,Fe,Al)(Si,Al)₂O₆ | C2/c (15) | mC | rock-forming: volcanic, basalt, ophiolite | [HoM augite](https://www.handbookofmineralogy.org/pdfs/augite.pdf); OF98 |
| Pigeonite | (Mg,Fe,Ca)₂Si₂O₆ | P2₁/c (14) | mP | accessory: volcanic, basalt | [HoM pigeonite](https://www.handbookofmineralogy.org/pdfs/pigeonite.pdf); B1413 |
| Diopside–hedenbergite | CaMgSi₂O₆–CaFeSi₂O₆ | C2/c (15) | mC | accessory: foldBelt, granite, carbonate; rare: shield, ophiolite | [HoM diopside](https://www.handbookofmineralogy.org/pdfs/diopside.pdf), [HoM hedenbergite](https://www.handbookofmineralogy.org/pdfs/hedenbergite.pdf); M18d |
| Jadeite (jade) | NaAlSi₂O₆ | C2/c (15) | mC | gem: ophiolite; rare: foldBelt | [HoM jadeite](https://www.handbookofmineralogy.org/pdfs/jadeite.pdf) |
| Enstatite | MgSiO₃ | Pbca (61) | oP | rock-forming: ophiolite; accessory: shield, volcanic; rare: basalt | [HoM enstatite](https://www.handbookofmineralogy.org/pdfs/enstatite.pdf); OF12 |
| Olivine (forsterite) | (Mg,Fe)₂SiO₄ | Pbnm (= Pnma) (62) | oP | rock-forming: ophiolite; accessory: volcanic, basalt; rare: shield, carbonate | [HoM forsterite](https://www.handbookofmineralogy.org/pdfs/forsterite.pdf); OF98, OF12, M12 |
| Antigorite (serpentine) | Mg₃Si₂O₅(OH)₄ | Cm (8) | mC | rock-forming: ophiolite | [HoM antigorite](https://www.handbookofmineralogy.org/pdfs/antigorite.pdf) |
| Lizardite (serpentine) | Mg₃Si₂O₅(OH)₄ | P31m (157) | hP | rock-forming: ophiolite | [HoM lizardite](https://www.handbookofmineralogy.org/pdfs/lizardite.pdf) |
| Clinochrysotile (serpentine asbestos) | Mg₃Si₂O₅(OH)₄ | C2/m (12) | mC | accessory: ophiolite | [COD 1010960](https://www.crystallography.net/cod/1010960.html), [HoM clinochrysotile](https://www.handbookofmineralogy.org/pdfs/clinochrysotile.pdf); M8d |
| Talc (soapstone) | Mg₃Si₄O₁₀(OH)₂ | P-1 (1A); C2/c (2M₁) (2) | aP | rock-forming: ophiolite; accessory: foldBelt; rare: carbonate | [HoM talc](https://www.handbookofmineralogy.org/pdfs/talc.pdf); M8d |
| Calcite (limestone, chalk, marble) | CaCO₃ | R-3c (167) | hR | rock-forming: foldBelt, carbonate; accessory: granite, volcanic, basalt, clastic; rare: ophiolite, alluvium | [HoM calcite](https://www.handbookofmineralogy.org/pdfs/calcite.pdf); M22c, M23 |
| Dolomite | CaMg(CO₃)₂ | R-3 (148) | hR | rock-forming: carbonate; accessory: foldBelt, clastic; rare: ophiolite | [HoM dolomite](https://www.handbookofmineralogy.org/pdfs/dolomite.pdf); M32a, M30b |
| Aragonite | CaCO₃ | Pmcn (= Pnma) (62) | oP | accessory: carbonate | [HoM aragonite](https://www.handbookofmineralogy.org/pdfs/aragonite.pdf) |
| Magnesite | MgCO₃ | R-3c (167) | hR | accessory: ophiolite | [HoM magnesite](https://www.handbookofmineralogy.org/pdfs/magnesite.pdf) |
| Ankerite | Ca(Fe,Mg)(CO₃)₂ | R-3 (148) | hR | accessory: shield, foldBelt | [HoM ankerite](https://www.handbookofmineralogy.org/pdfs/ankerite.pdf); M22c |

**Metamorphic, skarn and accessory minerals**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Almandine (garnet) | Fe₃Al₂(SiO₄)₃ | Ia-3d (230) | cI | accessory: shield, foldBelt; rare: granite, clastic, alluvium | [HoM almandine](https://www.handbookofmineralogy.org/pdfs/almandine.pdf); M39e |
| Andradite–grossular (garnet) | Ca₃(Fe,Al)₂(SiO₄)₃ | Ia-3d (230) | cI | accessory: granite, carbonate; rare: ophiolite | [HoM andradite](https://www.handbookofmineralogy.org/pdfs/andradite.pdf), [HoM grossular](https://www.handbookofmineralogy.org/pdfs/grossular.pdf); M18d |
| Kyanite | Al₂SiO₅ | P-1 (2) | aP | accessory: shield, foldBelt | [HoM kyanite](https://www.handbookofmineralogy.org/pdfs/kyanite.pdf) |
| Andalusite | Al₂SiO₅ | Pnnm (58) | oP | accessory: foldBelt; rare: granite | [HoM andalusite](https://www.handbookofmineralogy.org/pdfs/andalusite.pdf) |
| Sillimanite | Al₂SiO₅ | Pbnm (= Pnma) (62) | oP | accessory: shield, foldBelt | [HoM sillimanite](https://www.handbookofmineralogy.org/pdfs/sillimanite.pdf) |
| Staurolite | (Fe,Mg)₂Al₉(Si,Al)₄O₂₀(O,OH)₄ | C2/m (12) | mC | accessory: foldBelt | [HoM staurolite](https://www.handbookofmineralogy.org/pdfs/staurolite.pdf) |
| Cordierite (gem name iolite) | (Mg,Fe)₂Al₄Si₅O₁₈ | Cccm (66) | oC | accessory: shield, foldBelt; rare: granite | [HoM cordierite](https://www.handbookofmineralogy.org/pdfs/cordierite.pdf) |
| Lawsonite | CaAl₂Si₂O₇(OH)₂·H₂O | Cmcm (Ccmm) (63) | oC | rare: foldBelt, ophiolite | [COD 9001710](https://www.crystallography.net/cod/9001710.html), [HoM lawsonite](https://www.handbookofmineralogy.org/pdfs/lawsonite.pdf) |
| Epidote | Ca₂(Al,Fe)₃(SiO₄)₃(OH) | P2₁/m (11) | mP | accessory: foldBelt, granite, basalt, carbonate | [HoM epidote](https://www.handbookofmineralogy.org/pdfs/epidote.pdf); M18d, M23 |
| Wollastonite | CaSiO₃ | P-1 (also P2₁/a, 2M) (2) | aP | accessory: granite, carbonate | [HoM wollastonite](https://www.handbookofmineralogy.org/pdfs/wollastonite.pdf), [COD 9005777](https://www.crystallography.net/cod/9005777.html) |
| Vesuvianite | Ca₁₀Mg₂Al₄(SiO₄)₅(Si₂O₇)₂(OH)₄ | P4/nnc (126) | tP | rare: granite, ophiolite, carbonate | [HoM vesuvianite](https://www.handbookofmineralogy.org/pdfs/vesuvianite.pdf) |
| Spinel | MgAl₂O₄ | Fd-3m (227) | cF | rare: carbonate | [COD 8103494](https://www.crystallography.net/cod/8103494.html); occurrence **[unverified]** |
| Fluorapatite | Ca₅(PO₄)₃F | P6₃/m (176) | hP | accessory: shield, granite, volcanic, basalt; rare: foldBelt | [HoM fluorapatite](https://www.handbookofmineralogy.org/pdfs/fluorapatite.pdf); OF98 |
| Zircon | ZrSiO₄ | I4₁/amd (141) | tI | accessory: shield, granite, alluvium; rare: foldBelt, volcanic, clastic | [HoM zircon](https://www.handbookofmineralogy.org/pdfs/zircon.pdf); M39c, M39e |
| Rutile | TiO₂ | P4₂/mnm (136) | tP | accessory: shield, foldBelt; rare: granite, clastic, alluvium | [HoM rutile](https://www.handbookofmineralogy.org/pdfs/rutile.pdf); M39c |
| Monazite-(Ce) | (Ce,La,Nd,Th)PO₄ | P2₁/n (= P2₁/c) (14) | mP | rare: shield, granite, alluvium | [HoM monazite-Ce](https://www.handbookofmineralogy.org/pdfs/monazite-Ce.pdf); M39e |
| Brucite | Mg(OH)₂ | P-3m1 (164) | hP | accessory: ophiolite; rare: carbonate | [HoM brucite](https://www.handbookofmineralogy.org/pdfs/brucite.pdf); M8d |

**Iron ores, oxides and black sands**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Magnetite | Fe₃O₄ | Fd-3m (227) | cF | ore: shield, granite, basalt, carbonate; accessory: foldBelt, volcanic, ophiolite, alluvium; rare: clastic | [HoM magnetite](https://www.handbookofmineralogy.org/pdfs/magnetite.pdf); M28b, M18d, OF98, M39a |
| Hematite | Fe₂O₃ | R-3c (167) | hR | ore: shield, alluvium; accessory: foldBelt, volcanic, clastic; rare: granite | [HoM hematite](https://www.handbookofmineralogy.org/pdfs/hematite.pdf); M28b, M22c |
| Ilmenite | FeTiO₃ | R-3 (148) | hR | ore: basalt; accessory: shield, granite, alluvium | [HoM ilmenite](https://www.handbookofmineralogy.org/pdfs/ilmenite.pdf); OF98, M39c |
| Siderite | FeCO₃ | R-3c (167) | hR | accessory: shield, foldBelt, clastic | [HoM siderite](https://www.handbookofmineralogy.org/pdfs/siderite.pdf); M28b, M22c |
| Goethite (bog iron, laterite) | FeO(OH) | Pbnm (= Pnma) (62) | oP | ore: alluvium; accessory: clastic; rare: volcanic | [HoM goethite](https://www.handbookofmineralogy.org/pdfs/goethite.pdf); M38a, M25e |
| Lepidocrocite | FeO(OH) | Cmc2₁ (36) | oC | rare: alluvium | [HoM lepidocrocite](https://www.handbookofmineralogy.org/pdfs/lepidocrocite.pdf) |
| Gibbsite | Al(OH)₃ | P2₁/n (= P2₁/c) (14) | mP | accessory: alluvium | [HoM gibbsite](https://www.handbookofmineralogy.org/pdfs/gibbsite.pdf) |
| Chromite | FeCr₂O₄ | Fd-3m (227) | cF | accessory: ophiolite; rare: shield | [HoM chromite](https://www.handbookofmineralogy.org/pdfs/chromite.pdf); M8a |

**Copper, silver, lead, zinc, tin and gold**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Pyrite | FeS₂ | Pa-3 (205) | cP | ore: ophiolite; accessory: shield, foldBelt, granite, volcanic, basalt, carbonate, clastic | [HoM pyrite](https://www.handbookofmineralogy.org/pdfs/pyrite.pdf); M24a, M36a, M17, M23, M32a, M30b |
| Marcasite | FeS₂ | Pnnm (58) | oP | accessory: carbonate, clastic; rare: ophiolite | [HoM marcasite](https://www.handbookofmineralogy.org/pdfs/marcasite.pdf); M32a, M24a |
| Chalcopyrite | CuFeS₂ | I-42d (122) | tI | ore: volcanic, ophiolite; accessory: shield, foldBelt, granite, carbonate, clastic; rare: basalt | [HoM chalcopyrite](https://www.handbookofmineralogy.org/pdfs/chalcopyrite.pdf); M17, M24a, M36b, M36a, M18d, M32a, M30b, M23 |
| Bornite | Cu₅FeS₄ | Pbca (61) | oP | accessory: volcanic, clastic; rare: basalt, carbonate | [HoM bornite](https://www.handbookofmineralogy.org/pdfs/bornite.pdf); M17, M30b, M23, M32a |
| Chalcocite (red-bed copper) | Cu₂S | P2₁/c or Pc (14) | mP | ore: clastic; accessory: volcanic, basalt; rare: carbonate | [HoM chalcocite](https://www.handbookofmineralogy.org/pdfs/chalcocite.pdf); M30b, M23, M25e, M32a |
| Covellite | CuS | P6₃/mmc (194) | hP | accessory: volcanic; rare: carbonate | [HoM covellite](https://www.handbookofmineralogy.org/pdfs/covellite.pdf); M25e, M32a |
| Enargite | Cu₃AsS₄ | Pmn2₁ (31) | oP | accessory: volcanic; rare: carbonate | [HoM enargite](https://www.handbookofmineralogy.org/pdfs/enargite.pdf); M17, M25e, M32a |
| Malachite | Cu₂CO₃(OH)₂ | P2₁/a (= P2₁/c) (14) | mP | ore: volcanic; accessory: clastic; rare: ophiolite, carbonate | [HoM malachite](https://www.handbookofmineralogy.org/pdfs/malachite.pdf) |
| Azurite | Cu₃(CO₃)₂(OH)₂ | P2₁/c (14) | mP | ore: volcanic; accessory: carbonate, clastic | [HoM azurite](https://www.handbookofmineralogy.org/pdfs/azurite.pdf) |
| Native copper | Cu | Fm-3m (225) | cF | ore: basalt; rare: volcanic, clastic | [HoM copper](https://www.handbookofmineralogy.org/pdfs/copper.pdf); M23 |
| Cuprite | Cu₂O | Pn-3m (224) | cP | accessory: volcanic; rare: basalt, ophiolite, clastic | [HoM cuprite](https://www.handbookofmineralogy.org/pdfs/cuprite.pdf) |
| Galena (silver and lead ore) | PbS | Fm-3m (225) | cF | ore: foldBelt, volcanic, carbonate; accessory: granite; rare: clastic | [HoM galena](https://www.handbookofmineralogy.org/pdfs/galena.pdf); M22c, M25b, M32a, M15b, M30b |
| Sphalerite | ZnS | F-43m (216) | cF | ore: volcanic, carbonate; accessory: foldBelt, granite, ophiolite; rare: clastic | [HoM sphalerite](https://www.handbookofmineralogy.org/pdfs/sphalerite.pdf); M22c, M25b, M32a, M15b, M24a, M30b |
| Tetrahedrite–tennantite | (Cu,Fe,Ag)₁₂(Sb,As)₄S₁₃ | I-43m (217) | cI | accessory: foldBelt, volcanic; rare: granite, carbonate | [HoM tetrahedrite](https://www.handbookofmineralogy.org/pdfs/tetrahedrite.pdf), [HoM tennantite](https://www.handbookofmineralogy.org/pdfs/tennantite.pdf); M22c, M17, M32a |
| Acanthite ("argentite") | Ag₂S | P2₁/n (= P2₁/c) (14) | mP | accessory: foldBelt, volcanic | [HoM acanthite](https://www.handbookofmineralogy.org/pdfs/acanthite.pdf); M22c, M25c |
| Pyrargyrite (silver sulfosalt) | Ag₃SbS₃ | R3c (161) | hR | accessory: foldBelt, volcanic | [HoM pyrargyrite](https://www.handbookofmineralogy.org/pdfs/pyrargyrite.pdf) |
| Stephanite | Ag₅SbS₄ | Cmc2₁ (36) | oC | rare: foldBelt, volcanic | [HoM stephanite](https://www.handbookofmineralogy.org/pdfs/stephanite.pdf); M19a |
| Native silver | Ag | Fm-3m (225) | cF | ore: foldBelt; accessory: basalt; rare: clastic | [HoM silver](https://www.handbookofmineralogy.org/pdfs/silver.pdf); M23, M30b |
| Gold | Au | Fm-3m (225) | cF | ore: shield, foldBelt, volcanic, alluvium | [HoM gold](https://www.handbookofmineralogy.org/pdfs/gold.pdf); M36a, M36b, M25a, M39a |
| Arsenopyrite | FeAsS | P2₁/c (14) | mP | accessory: shield, foldBelt, granite; rare: volcanic | [HoM arsenopyrite](https://www.handbookofmineralogy.org/pdfs/arsenopyrite.pdf); M36b, M36a, M15b, M25c |
| Smithsonite (calamine) | ZnCO₃ | R-3c (167) | hR | ore: carbonate | [HoM smithsonite](https://www.handbookofmineralogy.org/pdfs/smithsonite.pdf) |
| Hemimorphite (calamine) | Zn₄Si₂O₇(OH)₂·H₂O | Imm2 (44) | oI | ore: carbonate; rare: foldBelt, volcanic | [HoM hemimorphite](https://www.handbookofmineralogy.org/pdfs/hemimorphite.pdf) |
| Cerussite | PbCO₃ | Pmcn (= Pnma) (62) | oP | accessory: carbonate; rare: foldBelt, volcanic | [HoM cerussite](https://www.handbookofmineralogy.org/pdfs/cerussite.pdf) |
| Barite | BaSO₄ | Pnma (62) | oP | accessory: foldBelt, volcanic, carbonate | [HoM baryte](https://www.handbookofmineralogy.org/pdfs/baryte.pdf); M22c, M17, M32a |
| Fluorite | CaF₂ | Fm-3m (225) | cF | accessory: granite, volcanic, carbonate | [HoM fluorite](https://www.handbookofmineralogy.org/pdfs/fluorite.pdf); M15b, M25b, M32b |
| Cassiterite (tin) | SnO₂ | P4₂/mnm (136) | tP | ore: granite, alluvium; rare: volcanic | [HoM cassiterite](https://www.handbookofmineralogy.org/pdfs/cassiterite.pdf); M15b, M39e, M25h |
| Stannite | Cu₂FeSnS₄ | I-42m (121) | tI | rare: granite | [HoM stannite](https://www.handbookofmineralogy.org/pdfs/stannite.pdf); M15b |
| Ferberite (wolframite) | FeWO₄ | P2/c (13) | mP | accessory: granite | [HoM ferberite](https://www.handbookofmineralogy.org/pdfs/ferberite.pdf); M15b |
| Scheelite | CaWO₄ | I4₁/a (88) | tI | accessory: granite; rare: shield, foldBelt, carbonate | [HoM scheelite](https://www.handbookofmineralogy.org/pdfs/scheelite.pdf); M15b, M36a, M36b |
| Molybdenite | MoS₂ | P6₃/mmc (2H) (194) | hP | accessory: granite, volcanic | [HoM molybdenite](https://www.handbookofmineralogy.org/pdfs/molybdenite.pdf); M15b, M17 |
| Pentlandite | (Fe,Ni)₉S₈ | Fm-3m (225) | cF | rare: ophiolite | [HoM pentlandite](https://www.handbookofmineralogy.org/pdfs/pentlandite.pdf) |
| Heazlewoodite | Ni₃S₂ | R32 (155) | hR | rare: ophiolite | [HoM heazlewoodite](https://www.handbookofmineralogy.org/pdfs/heazlewoodite.pdf) |

**Gems and pegmatite minerals**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Diamond | C | Fd-3m (227) | cF | gem: shield | [HoM diamond](https://www.handbookofmineralogy.org/pdfs/diamond.pdf); M12 |
| Beryl (emerald, aquamarine) | Be₃Al₂Si₆O₁₈ | P6/mcc (192) | hP | gem: foldBelt, granite | [HoM beryl](https://www.handbookofmineralogy.org/pdfs/beryl.pdf); M15b |
| Topaz | Al₂SiO₄(F,OH)₂ | Pbnm (= Pnma) (62) | oP | gem: granite; rare: volcanic, alluvium | [HoM topaz](https://www.handbookofmineralogy.org/pdfs/topaz.pdf); M39e |
| Tourmaline (schorl, elbaite) | Na(Fe,Li,Al)₃Al₆(BO₃)₃Si₆O₁₈(OH)₄ | R3m (160) | hR | accessory: granite; rare: foldBelt | [HoM schorl](https://www.handbookofmineralogy.org/pdfs/schorl.pdf), [HoM elbaite](https://www.handbookofmineralogy.org/pdfs/elbaite.pdf) |
| Columbite | FeNb₂O₆ | Pbcn (60) | oP | rare: granite | [HoM ferrocolumbite](https://www.handbookofmineralogy.org/pdfs/ferrocolumbite.pdf) |
| Spodumene | LiAlSi₂O₆ | C2/c (15) | mC | rare: granite | [HoM spodumene](https://www.handbookofmineralogy.org/pdfs/spodumene.pdf) |
| Bertrandite | Be₄Si₂O₇(OH)₂ | Cmc2₁ (36) | oC | rare: granite | [HoM bertrandite](https://www.handbookofmineralogy.org/pdfs/bertrandite.pdf) |
| Corundum (ruby, sapphire) | Al₂O₃ | R-3c (167) | hR | gem: basalt, carbonate | [HoM corundum](https://www.handbookofmineralogy.org/pdfs/corundum.pdf); the two bedrocks are the repo rule |
| Lazurite (lapis lazuli) | (Na,Ca)₈(AlSiO₄)₆(SO₄,S,Cl)₂ | P-43n (218) | cP | gem: carbonate | [HoM lazurite](https://www.handbookofmineralogy.org/pdfs/lazurite.pdf) |
| Turquoise | CuAl₆(PO₄)₄(OH)₈·4H₂O | P-1 (2) | aP | gem: volcanic, clastic | [HoM turquoise](https://www.handbookofmineralogy.org/pdfs/turquoise.pdf) |

**Reagents and salts**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Sulfur | α-S₈ | Fddd (70) | oF | ore: volcanic; rare: clastic | [HoM sulphur](https://www.handbookofmineralogy.org/pdfs/sulphur.pdf), [COD 9011362](https://www.crystallography.net/cod/9011362.html); M25e, M27a |
| Cinnabar (quicksilver ore) | HgS | P3₁21 or P3₂21 (152) | hP | ore: volcanic | [HoM cinnabar](https://www.handbookofmineralogy.org/pdfs/cinnabar.pdf); M27a |
| Alunite (alum ore) | KAl₃(SO₄)₂(OH)₆ | R-3m (166) | hR | ore: volcanic | [HoM alunite](https://www.handbookofmineralogy.org/pdfs/alunite.pdf); M25e |
| Potassium alum | KAl(SO₄)₂·12H₂O | Pa-3 (205) | cP | ore: volcanic, clastic | [HoM potassiumalum](https://www.handbookofmineralogy.org/pdfs/potassiumalum.pdf), [COD 2102034](https://www.crystallography.net/cod/2102034.html) |
| Alunogen | Al₂(SO₄)₃·17H₂O | P-1 (2) | aP | accessory: clastic; rare: volcanic | [HoM alunogen](https://www.handbookofmineralogy.org/pdfs/alunogen.pdf) |
| Melanterite (green vitriol) | FeSO₄·7H₂O | P2₁/c (14) | mP | ore: clastic; rare: volcanic | [HoM melanterite](https://www.handbookofmineralogy.org/pdfs/melanterite.pdf) |
| Jarosite | KFe₃(SO₄)₂(OH)₆ | R-3m (166) | hR | accessory: volcanic, clastic | [HoM jarosite](https://www.handbookofmineralogy.org/pdfs/jarosite.pdf); M25e |
| Gypsum (alabaster) | CaSO₄·2H₂O | I2/a (= C2/c) (15) | mC | ore: clastic; accessory: alluvium; rare: volcanic, carbonate | [HoM gypsum](https://www.handbookofmineralogy.org/pdfs/gypsum.pdf); M30b, M32b |
| Anhydrite | CaSO₄ | Amma (= Cmcm) (63) | oC | accessory: volcanic, clastic; rare: carbonate | [HoM anhydrite](https://www.handbookofmineralogy.org/pdfs/anhydrite.pdf), [COD 5000040](https://www.crystallography.net/cod/5000040.html); M30b, M17, M32b |
| Halite (rock salt, brine, playa and sea salt) | NaCl | Fm-3m (225) | cF | ore: clastic, alluvium | [HoM halite](https://www.handbookofmineralogy.org/pdfs/halite.pdf); M30b |
| Sylvite | KCl | Fm-3m (225) | cF | accessory: clastic | [HoM sylvite](https://www.handbookofmineralogy.org/pdfs/sylvite.pdf); M30b |
| Polyhalite | K₂Ca₂Mg(SO₄)₄·2H₂O | P-1 (2) | aP | accessory: clastic; rare: alluvium | [HoM polyhalite](https://www.handbookofmineralogy.org/pdfs/polyhalite.pdf) |
| Carnallite | KMgCl₃·6H₂O | Pnna (52) | oP | rare: clastic | [HoM carnallite](https://www.handbookofmineralogy.org/pdfs/carnallite.pdf) |
| Niter (saltpetre) | KNO₃ | Pmcn (= Pnma) (62) | oP | ore: carbonate, alluvium | [HoM niter](https://www.handbookofmineralogy.org/pdfs/niter.pdf) |
| Nitrocalcite (cave saltpetre) | Ca(NO₃)₂·4H₂O | P2₁/n (= P2₁/c) (14) | mP | accessory: carbonate; rare: alluvium | [HoM nitrocalcite](https://www.handbookofmineralogy.org/pdfs/nitrocalcite.pdf) |
| Nitratine | NaNO₃ | R-3c (167) | hR | accessory: alluvium; rare: carbonate | [HoM nitratine](https://www.handbookofmineralogy.org/pdfs/nitratine.pdf) |
| Natron | Na₂CO₃·10H₂O | Cc (9) | mC | ore: alluvium | [HoM natron](https://www.handbookofmineralogy.org/pdfs/natron.pdf) |
| Trona (soda) | Na₃(HCO₃)(CO₃)·2H₂O | I2/a (= C2/c) (15) | mC | ore: alluvium | [HoM trona](https://www.handbookofmineralogy.org/pdfs/trona.pdf) |
| Mirabilite | Na₂SO₄·10H₂O | P2₁/c (14) | mP | accessory: alluvium | [HoM mirabilite](https://www.handbookofmineralogy.org/pdfs/mirabilite.pdf) |
| Thenardite | Na₂SO₄ | Fddd (70) | oF | accessory: alluvium | [HoM thenardite](https://www.handbookofmineralogy.org/pdfs/thenardite.pdf) |
| Borax | Na₂B₄O₅(OH)₄·8H₂O | C2/c (15) | mC | ore: alluvium | [HoM borax](https://www.handbookofmineralogy.org/pdfs/borax.pdf) |
| Ulexite | NaCaB₅O₆(OH)₆·5H₂O | P-1 (2) | aP | accessory: alluvium | [HoM ulexite](https://www.handbookofmineralogy.org/pdfs/ulexite.pdf) |

**Minerals of gas cavities and of cooled lava**

| Mineral | Formula | Space group (no.) | Lattice | Role and bedrock | Source |
|---|---|---|---|---|---|
| Natrolite | Na₂Al₂Si₃O₁₀·2H₂O | Fdd2 (43) | oF | accessory: basalt; rare: shield, foldBelt, granite | [HoM natrolite](https://www.handbookofmineralogy.org/pdfs/natrolite.pdf) |
| Mesolite | Na₂Ca₂Al₆Si₉O₃₀·8H₂O | Fdd2 (43) | oF | accessory: basalt; rare: volcanic | [HoM mesolite](https://www.handbookofmineralogy.org/pdfs/mesolite.pdf) |
| Analcime | NaAlSi₂O₆·H₂O | Ia-3d (and lower) (230) | cI | accessory: basalt; rare: clastic | [HoM analcime](https://www.handbookofmineralogy.org/pdfs/analcime.pdf) |
| Stilbite-Ca | NaCa₄(Si₂₇Al₉)O₇₂·28H₂O | F2/m (= C2/m) (12) | mC | accessory: volcanic, basalt; rare: clastic | [HoM stilbite-Ca](https://www.handbookofmineralogy.org/pdfs/stilbite-Ca.pdf), [COD 9001863](https://www.crystallography.net/cod/9001863.html) |
| Heulandite | (Ca,Na)₅(Si₂₇Al₉)O₇₂·26H₂O | C2/m (12) | mC | accessory: volcanic, basalt | [HoM heulandite](https://www.handbookofmineralogy.org/pdfs/heulandite.pdf) |
| Prehnite | Ca₂Al₂Si₃O₁₀(OH)₂ | P2cm (= Pma2) (28) | oP | accessory: basalt; rare: foldBelt | [HoM prehnite](https://www.handbookofmineralogy.org/pdfs/prehnite.pdf) |
| Fluorapophyllite | KCa₄Si₈O₂₀F·8H₂O | P4/mnc (128) | tP | accessory: basalt; rare: granite | [HoM fluorapophyllite](https://www.handbookofmineralogy.org/pdfs/fluorapophyllite.pdf) |
| Mordenite | (Na₂,Ca,K₂)Al₂Si₁₀O₂₄·7H₂O | Cmcm or Cmc2₁ (63) | oC | rare: volcanic, basalt, clastic | [HoM mordenite](https://www.handbookofmineralogy.org/pdfs/mordenite.pdf) |
| Ferrierite-Mg | (Mg,Na,K)₂Mg(Si,Al)₁₈O₃₆·9H₂O | Immm (71) | oI | rare: volcanic | [COD 9008378](https://www.crystallography.net/cod/9008378.html); RICE |
| Cristobalite (low) | SiO₂ | P4₁2₁2 (92) | tP | accessory: volcanic; rare: basalt | [HoM cristobalite](https://www.handbookofmineralogy.org/pdfs/cristobalite.pdf); M25h |
| Leucite | KAlSi₂O₆ | I4₁/a (88) | tI | rare: volcanic | [HoM leucite](https://www.handbookofmineralogy.org/pdfs/leucite.pdf) |

**What a bedrock gives that has no lattice**

| Material | Why it has none | Bedrock in the repo | Source |
|---|---|---|---|
| Obsidian | Volcanic glass: the lava cooled before crystals could grow | volcanic | `USGS-OBS` |
| Pumice and pozzolana | Frothy volcanic glass, with some crystals in it | volcanic | `RR9906` p. 9 (PDF p. 11); pozzolana **[unverified]** |
| Opal | Amorphous hydrated silica. Partly ordered opal-CT exists, and is no clean lattice **[unverified]** | clastic, basalt | `B1042G` |
| Amber | Fossil resin, usually amorphous | clastic, alluvium | `GIP` |
| Jet, coal, lignite | Organic matter. The minerals in coal (pyrite, clays) have lattices, the coal has not | clastic | `GIP` (jet); `RR9903` (coal) |
| Oil, naphtha, brine | Liquids | clastic | – |
| Quicksilver | A liquid. Its ore cinnabar is hP; frozen mercury is R-3m, hR | volcanic | [HoM mercury](https://www.handbookofmineralogy.org/pdfs/mercury.pdf) |
| Pyrrhotite | Has a lattice, but which one depends on the polytype (monoclinic or hexagonal), so it is in no cell of the matrix | ophiolite, shield, granite | [HoM pyrrhotite](https://www.handbookofmineralogy.org/pdfs/pyrrhotite.pdf), M24a |
| Titanite | The same: P2₁/a (mP) or A2/a (mC) | granite, shield | [HoM titanite](https://www.handbookofmineralogy.org/pdfs/titanite.pdf) |
| Tridymite | The same: several forms | volcanic | [HoM tridymite](https://www.handbookofmineralogy.org/pdfs/tridymite.pdf) |
| Truesilver, mana crystal, windcrystal, sunstone, stormglass and the other arcane materials | Invented | various | – |

Stones that are mixtures take the lattices of their minerals: field stone and boulders those of any rock the ice or a river brought, millstone those of sandstone or basalt, whetstone mainly quartz. Pearl and precious coral are calcium carbonate made by animals (aragonite oP, calcite hR; which of the two for each: **[unverified]**) and depend on no bedrock.

## 5. By bedrock

- **`shield`: aP, mC, hP.** Granite and gneiss of plagioclase, microcline, orthoclase, quartz, biotite and hornblende. Banded iron adds cF (magnetite) and hR (hematite, siderite) beside chert (hP) [M28b]. Its two rarest gifts, diamond and gold, are both cF. Cordierite (oC) and sillimanite (oP) sit in the high-grade gneiss. No lattice marks it: in bulk it is the granite again.
- **`foldBelt`: mC, hP, hR.** Slate and schist are mica, chlorite and quartz; marble is calcite and dolomite. It is the home of the metamorphic index minerals: garnet (cI), kyanite (aP), andalusite and sillimanite (oP), staurolite (mC), cordierite (oC). Silver comes as galena (cF), with tetrahedrite (cI), acanthite (mP) and pyrargyrite (hR). Emerald is beryl, hP; the USGS model for emerald veins puts them in black shale [M31c], and HoM also names metamorphic mafic rocks, so a fold belt fits.
- **`granite`: aP, mC, hP.** The clearest ore is cassiterite, tP [M15b, M15c]. With it come wolframite (mP), scheelite (tI), molybdenite and beryl (hP), topaz (oP), tourmaline (hR) and fluorite (cF). Skarn at its edge gives magnetite (cF), andradite–grossular (cI), diopside–hedenbergite (mC), epidote (mP) [M18d]. Kaolin is aP.
- **`volcanic`: aP, mC.** All 14 lattices are here, as in the fold belt: hot water carries many elements through both. Ores: chalcopyrite (tI) and pyrite (cP) with anhydrite (oC) in porphyry copper [M17], enargite (oP) and alunite (hR) above it [M25e], cinnabar (hP) [M27a]. Sulfur (oF) is its marker. Two of its four stones, obsidian and pumice, have no lattice.
- **`basalt`: aP, mC.** Plagioclase and augite, with olivine (oP). Native copper is cF [M23], black sands are magnetite (cF) and ilmenite (hR). The gas cavities are the interesting part: natrolite and mesolite (oF), analcime (cI), stilbite and heulandite (mC), apophyllite (tP), prehnite (oP). Agate is quartz (hP) with some moganite (mC).
- **`ophiolite`: oP, aP, mC, hP.** The only bedrock where oP builds the rock. Serpentine splits by species: antigorite mC, lizardite hP. Soapstone is talc, aP. Massive sulfide is pyrite (cP) with chalcopyrite (tI) and sphalerite (cF) [M24a]. Both jades, jadeite and nephrite, are mC. Jadeite and lawsonite (oC) are strictly minerals of the high-pressure rocks beside an ophiolite, not of the ocean floor itself.
- **`carbonate`: hR, hP.** Calcite and dolomite, with flint and chert (quartz, some moganite). Lead and zinc are galena and sphalerite, both cF, with marcasite (oP) [M32a, M32b]. Calamine is two minerals: smithsonite (hR) and hemimorphite (oI). Cave saltpetre is niter (oP) and nitrocalcite (mP). Contact and marble gems: corundum (hR), lazurite (cP), spinel (cF).
- **`clastic`: hP, aP, mC.** Quartz, feldspar and clay. Its salts are what is special: halite and sylvite (cF), gypsum (mC), anhydrite (oC). Red-bed copper is chalcocite (mP) with bornite (oP) [M30b]. Alum shale weathers to melanterite (mP), alunogen (aP) and alum (cP). Coal, amber, jet and opal have no lattice.
- **`alluvium`: hP, aP, mC.** Whatever was eroded, less what weathers away: quartz, clay, then heavy sands of magnetite (cF), ilmenite (hR), zircon (tI), cassiterite (tP) and gold (cF) [M39a, M39c, M39e]. Its own minerals are those of soil and playa: goethite (oP), trona, natron and borax (mC), thenardite (oF). It has no signature of its own.

### By lattice

"Marks" is the ◆ of the matrix. "Common in" counts the bedrocks at ●● or more.

| Lattice | Rows | Rock-forming in | Common in | Absent from | Main minerals | Marks | How characteristic |
|---|---|---|---|---|---|---|---|
| aP | 11 | `shield`, `granite`, `volcanic`, `basalt`, `ophiolite`, `clastic`, `alluvium` | 9 of 9 | – | Plagioclase, microcline, kaolinite | – | None by itself: the commonest lattice of all |
| mP | 13 | – | 8 of 9 | – | Azurite, chalcocite, pigeonite, epidote | – | A lattice of weathered and secondary ore; builds no rock |
| mC | 26 | `shield`, `foldBelt`, `granite`, `volcanic`, `basalt`, `ophiolite`, `clastic`, `alluvium` | 9 of 9 | – | Orthoclase, mica, amphibole, augite, clay | – | None by itself: the lattice of the sheet and chain silicates |
| oP | 16 | `ophiolite` | 8 of 9 | – | Olivine, enstatite, topaz, goethite | `ophiolite` | Builds the rock only in the ophiolite |
| oC | 7 | – | 4 of 9 | – | Cordierite, anhydrite, lawsonite | – | Scattered: evaporites, high-grade gneiss, porphyry copper |
| oI | 2 | – | 1 of 9 | `shield`, `granite`, `basalt`, `ophiolite`, `clastic`, `alluvium` | Hemimorphite | `carbonate` | The best marker, on one mineral |
| oF | 4 | – | 3 of 9 | `ophiolite`, `carbonate` | Sulfur, natrolite, thenardite | `volcanic`, `basalt`, `alluvium` | A good marker: vent, gas cavity or playa |
| tP | 5 | – | 6 of 9 | – | Cassiterite, rutile, cristobalite | – | Weak as a lattice; cassiterite itself marks granite |
| tI | 5 | – | 8 of 9 | – | Zircon, chalcopyrite, scheelite | – | Weak: a trace of zircon or chalcopyrite is nearly everywhere |
| hR | 15 | `foldBelt`, `carbonate` | 9 of 9 | – | Calcite, dolomite, hematite, ilmenite | `foldBelt`, `carbonate` | Builds the rock only in limestone and marble; common as cement, vein or ore elsewhere |
| hP | 8 | `shield`, `foldBelt`, `granite`, `ophiolite`, `carbonate`, `clastic`, `alluvium` | 9 of 9 | – | Quartz, lizardite, beryl | – | None by itself: quartz |
| cP | 4 | – | 8 of 9 | `alluvium` | Pyrite, lazurite, alum | – | None: pyrite is everywhere but in loose cover |
| cI | 4 | – | 6 of 9 | – | Garnet, analcime, tetrahedrite | – | Weak as a lattice; almandine points to schist and gneiss, analcime to basalt |
| cF | 13 | – | 9 of 9 | – | Magnetite, galena, gold, halite, diamond | – | None as a lattice; halite marks the clastic basin, diamond the shield |

## 6. The 14 gem names of the proposal

Every lattice is right. "Second source" is a published structure in COD that gives the same space group.

| Lattice | Gem | Space group (HoM) | Second source | Verdict | Bedrock |
|---|---|---|---|---|---|
| aP | Kyanite | P-1 | [Winter & Ghose 1979](https://www.crystallography.net/cod/9000720.html) | Right | `foldBelt`, also the gneiss of `shield` |
| mP | Azurite | P2₁/c | [Belokoneva et al. 2001](https://www.crystallography.net/cod/9007013.html) | Right | `volcanic` in the repo (kind 18). In nature any weathered copper ore near carbonate rock |
| mC | Orthoclase | C2/m | [Prince et al. 1973](https://www.crystallography.net/cod/9000311.html) | Right, if it is orthoclase and not microcline (aP) | `granite`, `shield` |
| oP | Topaz | Pbnm (= Pnma) | [Wunder et al. 1993](https://www.crystallography.net/cod/9001514.html) | Right | `granite` |
| oC | Gallium | no HoM sheet; Cmce | [Sharma & Donohue 1962](https://www.crystallography.net/cod/9008085.html) | Lattice right, name wrong: not a mineral | none |
| oI | Hemimorphite | Imm2 | [Seryotkin & Bakakin 2011](https://www.crystallography.net/cod/1549512.html) | Right; Pnn2 only above about 3 GPa | `carbonate` |
| oF | Sulfur | Fddd | [Rettig & Trotter 1987](https://www.crystallography.net/cod/9011362.html) | Right for α-sulfur | `volcanic` |
| tP | Cassiterite | P4₂/mnm | [Baur & Khan 1971](https://www.crystallography.net/cod/1000062.html) | Right | `granite`, and stream tin on `alluvium` |
| tI | Zircon | I4₁/amd | [Robinson et al. 1971](https://www.crystallography.net/cod/5000119.html) | Right | `granite`, `shield`; crystals gather in the sands of `alluvium`. No rule gives it, although the catalogue in Appendix G.3 lists it |
| hR | Calcite | R-3c | [Graf 1961](https://www.crystallography.net/cod/9000095.html) | Right | `carbonate`, marble of `foldBelt` |
| hP | Beryl | P6/mcc | [Lee et al. 1995](https://www.crystallography.net/cod/5000094.html) | Right | `granite`; `foldBelt` as emerald |
| cP | Pyrite | Pa-3 | [Brostigen & Kjekshus 1969](https://www.crystallography.net/cod/5000115.html) | Right | All but `alluvium`; the main ore mineral in `ophiolite` |
| cI | Garnet | Ia-3d | [Novak & Gibbs 1971](https://www.crystallography.net/cod/9000233.html) | Right | `foldBelt` (almandine), skarn of `granite` and `carbonate` |
| cF | Halite | Fm-3m | [Walker et al. 2004](https://www.crystallography.net/cod/9003308.html) | Right | `clastic`, and playas |

**Gallium.** The USGS says that gallium is dispersed in other minerals, and that the few minerals of its own are too rare to be a source; the metal is a by-product of bauxite and zinc ore [`PP1802H`, `MCS-Ga`]. So it has no bedrock. The real choices for oC:

| Mineral | Space group | For | Against |
|---|---|---|---|
| **Cordierite**, gem name iolite | Cccm (66) | A true gem, blue to violet **[unverified: the color]**. Common in gneiss and schist, so it gives `shield` and `foldBelt` a gem | Its high-temperature form indialite is hexagonal |
| **Anhydrite** | Amma (= Cmcm, 63) | The commonest: a major part of evaporite beds, also in porphyry copper. Gives `clastic` a second name | Plain, and turns to gypsum when wet |
| **Lawsonite** | Cmcm (63) | The only one near an ophiolite | Obscure. Below room temperature its symmetry drops to primitive (Pmcn) |
| Bertrandite | Cmc2₁ (36) | Granite pegmatite, with beryl | Rare |
| Stephanite | Cmc2₁ (36) | A silver ore | Rare, and not a gem |

I recommend **cordierite, called Iolite**. It keeps the proposal's rule that a lattice has the name of a stone a person could wear.

**What the names leave out.** Going by the bedrock where each gem is most at home, `basalt` has no gem at all, and `alluvium` only what was washed into it. The ophiolite has only pyrite, which is everywhere. Natrolite for oF would serve basalt, and olivine (gem name peridot **[unverified]**) for oP the ophiolite, at the price of sulfur and topaz.

## 7. Where the mapping works and where it breaks down

**It works** as flavour in one direction, from a mineral to its rock: tin means granite, hemimorphite means weathered zinc in limestone, sulfur means a volcano, rock salt means a basin.

**It breaks down** as a rule, for these reasons:

1. **Many-to-many.** 97 of the 126 cells are ●● or more. A lattice describes how a mineral repeats in space, not what it is made of: rock salt, galena, gold, diamond, magnetite and sphalerite are all cF and come from five different kinds of place.
2. **Some bedrocks do not discriminate.** `shield` and `granite` are the same rock in bulk. `clastic` and `alluvium` are made of what the others lost. All four are aP, mC and hP.
3. **Some lattices are nearly absent from rock.** oI has two rows in the table, one of them (ferrierite) an oddity of altered volcanic ash. oF has four, oC seven, and none of them builds a stone the repo gives. tP and tI are only ever accessories and ores. By contrast mC has 26 rows.
4. **Glass and organic matter have no lattice**, and they are among the best-known gifts of two bedrocks: obsidian and pumice, coal and amber.
5. **One substance, several lattices.**
   - Quartz: low quartz is P3₁21 (or P3₂21) and stable below 573 °C (HoM); high quartz is P6₂22 ([COD 9005025](https://www.crystallography.net/cod/9005025.html)). Both are hP, so here temperature changes nothing. Low cristobalite is tP.
   - KAlSi₃O₈: sanidine and orthoclase are mC, microcline is aP. The slower a granite cooled, the more of it is microcline **[unverified: the cooling]**. So "potassium feldspar" is no lattice.
   - Leucite: I4₁/a (tI) when cold, Ia-3d (cI) when hot ([COD 9008149](https://www.crystallography.net/cod/9008149.html)). It grows as cubic crystals and keeps that outer shape.
   - Sulfur: oF as found; above about 96 °C a monoclinic form **[unverified: the temperature]**. Molten sulfur from a vent passes through it.
   - Silver sulfide: cubic above about 173 °C, mP below (HoM). "Argentite" in a museum is acanthite.
   - CaCO₃: calcite hR, aragonite oP. FeS₂: pyrite cP, marcasite oP. Al₂SiO₅: kyanite aP, andalusite and sillimanite oP. Carbon: diamond cF, graphite hP (2H).
6. **Solid solutions and order.** Plagioclase is C-1 or P-1 by composition and order: both aP. The garnet series stays Ia-3d. Analcime is reported as cubic, tetragonal, orthorhombic and monoclinic (HoM), and stands here as cI by its ideal form. Lazurite is P-43n on average, with triclinic and orthorhombic varieties in COD.
7. **Settings that look like different lattices.** Gypsum I2/a is C2/c; stilbite F2/m is C2/m; anhydrite Amma is Cmcm; topaz Pbnm is Pnma; kaolinite is given as P1 and as C1. The first letter alone misleads: gypsum is not a "body-centred" lattice of its own. The rule of the proposal that Monoclinic + I is Monoclinic C is right.
8. **Trigonal is not rhombohedral.** Quartz, cinnabar, brucite and lizardite are trigonal with an hP lattice; calcite, hematite, corundum, tourmaline and alunite are trigonal with hR. The proposal does this correctly.

## 8. What this could be used for (suggestions, not decided)

1. **Do not derive a lattice from the bedrock**, for a person or a place. The matrix has no signal strong enough, and the lattice of the proposal follows from a person's stats.
2. **Use it as lore.** Each gem name gets a home rock, so that a player who meets the stone in the world knows the word: kyanite and garnet `foldBelt`; orthoclase, topaz, beryl and cassiterite `granite`; sulfur and azurite `volcanic`; calcite and hemimorphite `carbonate`; halite `clastic`; pyrite `ophiolite`; iolite and zircon `shield`. Only `basalt` and `alluvium` stay without one.
3. **Rename Gallium** to Iolite (section 6). This also answers point 11 under "Open" in the proposal.
4. **If a gentle link is wanted**, let the bedrock of the home county decide which gem a person wears or is compared to, from the list in 2, and let nothing depend on it. It must stay out of the hashes of the world.
5. **No new resource is needed for this.** `Resource.cs` or section 14 of the map document already names azurite, topaz, beryl, garnet and sulphur, and holds cassiterite as tin, halite as salt, calcite as limestone and hemimorphite as calamine. Kyanite, orthoclase and pyrite are named nowhere, zircon only in the catalogue; they can stay lore.

## 9. The bedrock tables of the repo against the sources

No deposit rule was found to be wrong. Three things to know, none of them changed:

1. **Cover gives more than its text says.** `Bedrock.cs` says that `alluvium` "gives field stone and clay only" and Appendix F says "Field stone only; clay". Appendix D.2 also gives it amber by name (kind 42), and its conditions let it have stream tin (23), placer gold (30), bog iron (13), laterite (14) and the playa salts (8–10, 57, 59).
2. **Appendix F and the descriptions list only part of what Appendix D.2 gives.** Left out: whetstone (`foldBelt`); tourmaline (`granite`); lead-zinc, malachite and azurite, amethyst and agate, turquoise (`volcanic`); millstone, amethyst, ruby and sapphire, opal (`basalt`); marble, ruby and sapphire, lapis lazuli (`carbonate`); millstone, oil seeps, brine, jet, turquoise, opal (`clastic`). Only `shield` and `ophiolite` are complete. Rock crystal is given to all high ground, and named for `volcanic` alone.
3. **"Copper and tin come from different bedrock"** (section 14.4) is a simplification that serves trade. The USGS has tin deposits in volcanic rock too: tin in rhyolite [M25h] and porphyry tin [M20a].

## 10. Sources

**Read directly**

- **HoM** — Anthony, J. W., Bideaux, R. A., Bladh, K. W. & Nichols, M. C. (eds.) *Handbook of Mineralogy*. Mineralogical Society of America. One PDF per mineral, linked in the tables. Read: space group, cell, polymorphism and occurrence of every mineral linked.
- **COD** — *Crystallography Open Database*, https://www.crystallography.net/cod/. Read: space group, cell and reference of each entry linked, from the search export. The papers behind the entries were not opened.
- **IUCR85** — de Wolff, P. M. et al. "Nomenclature for crystal families, Bravais-lattice types and arithmetic classes." *Acta Cryst.* A41:278–280, 1985. https://www.iucr.org/resources/commissions/crystallographic-nomenclature/bravais
- **ITA** — *International Tables for Crystallography* A, 2016, Table 1.3.4.1. https://it.iucr.org/Ac/ch1o3v0001/table1o3o4o1/
- **M + number** — Cox, D. P. & Singer, D. A. (eds.) *Mineral Deposit Models*. USGS Bulletin 1693, 1986. https://pubs.usgs.gov/bul/1693/report.pdf. Used: 8a podiform chromite, 8d serpentine asbestos, 12 diamond pipes, 15b tin veins, 15c tin greisen, 17 porphyry copper, 18d iron skarn, 19a polymetallic replacement, 20a porphyry tin, 22c polymetallic veins, 23 basaltic copper, 24a Cyprus massive sulfide, 25a hot-spring gold, 25b Creede, 25c Comstock, 25e quartz-alunite gold, 25h rhyolite-hosted tin, 27a hot-spring mercury, 27c silica-carbonate mercury, 28b Algoma iron, 30b sediment-hosted copper, 31c emerald veins, 32a and 32b lead-zinc in carbonates, 36a and 36b gold-quartz veins and Homestake gold, 38a lateritic nickel, 39a, 39c and 39e placers.
- **B770** — Clarke, F. W. *The Data of Geochemistry*, 5th ed. USGS Bulletin 770, 1924. https://pubs.usgs.gov/bul/0770/report.pdf
- **OF98** — Johnson, J. A. et al. *Major- and trace-element analyses of Steens Basalt, southeastern Oregon*. USGS Open-File Report 98-482, 1998. https://pubs.usgs.gov/of/1998/0482/report.pdf
- **B1413** — Griggs, A. B., with a section on petrography by D. A. Swanson. *The Columbia River Basalt Group in the Spokane Quadrangle*. USGS Bulletin 1413, 1976. https://pubs.usgs.gov/bul/1413/report.pdf
- **OF12** — Blake, M. C., Bailey, E. H. & Wentworth, C. M. *The Cedars Ultramafic Mass, Sonoma County, California*. USGS Open-File Report 2012-1164. https://pubs.usgs.gov/of/2012/1164/of2012-1164_text.pdf
- **PP391C** — Schultz, L. G. *Quantitative interpretation of mineralogical composition … for the Pierre Shale*. USGS Professional Paper 391-C, 1964. https://pubs.usgs.gov/pp/0391c/report.pdf
- **BGS-GN** — British Geological Survey, Rock Classification Scheme, entry "Granite". https://webapps.bgs.ac.uk/bgsrcs/rcs_details.cfm?code=GN
- **RR9906**, **RR9903** — *BGS Rock Classification Scheme*, vol. 1 igneous (Gillespie & Styles 1999), https://nora.nerc.ac.uk/id/eprint/3223/1/RR99006.pdf, and vol. 3 sedimentary (Hallsworth & Knox 1999), https://nora.nerc.ac.uk/id/eprint/3227/1/RR99003.pdf
- **USGS-OBS** — USGS Volcano Hazards glossary, "Obsidian". https://volcanoes.usgs.gov/vsc/glossary/obsidian.html
- **B1042G** — *Gem Stones of the United States*. USGS Bulletin 1042-G. https://pubs.usgs.gov/bul/1042g/report.pdf
- **GIP** — *Natural Gemstones*. USGS General Interest Publication. https://pubs.usgs.gov/gip/7000029/report.pdf
- **PP1802H** — *Gallium*, chapter H of *Critical Mineral Resources of the United States*. USGS Professional Paper 1802-H. https://pubs.usgs.gov/pp/1802/h/pp1802h.pdf
- **MCS-Ga** — USGS *Mineral Commodity Summaries 2025*, gallium. https://pubs.usgs.gov/periodicals/mcs2025/mcs2025-gallium.pdf

**Read only as a search-index copy [partially verified]**

- **HP92** — Heaney, P. J. & Post, J. E. "The widespread distribution of a novel silica polymorph in microcrystalline quartz varieties." *Science* 255:441–443, 1992: moganite in agate, chalcedony, chert and flint. Its amounts were not read. https://pure.psu.edu/en/publications/the-widespread-distribution-of-a-novel-silica-polymorph-in-microc/
- **RICE** — Rice et al. on ferrierite in altered rhyolitic tuff near Lovelock, Nevada. *American Mineralogist* 77:314–328, 1992. https://www.osti.gov/biblio/7031406

**Not accessible on the research date**

- The RRUFF / IMA mineral list and the American Mineralogist Crystal Structure Database, mindat and the IUCr Online Dictionary refused automated reading (HTTP 403) or did not answer. COD carries many of the same American Mineralogist structures. So the IMA status of gallium was not read from the list itself: that it is no mineral rests on the absence of a HoM sheet and on the USGS text.
