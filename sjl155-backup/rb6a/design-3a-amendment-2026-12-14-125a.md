# Dated text under answer 125a: commit 3a's 29 step-d snippet moves admitted against the reference (design-3a 5.2; 101a; 125a)

Written 2026-12-14T20:55:05Z by the v13 fix 8 fixer (SJL-15.5 B-1 redo, B1_STAGE=RB-6), between runs (gated.txt "none 2026-12-14T20:24:29Z"), before any
retake of commit 3a's steps. A new file; it is not edited after its listing (a correction is a new file at a new path). Paths are
relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute.

**Whose decision.** The owner's answer 125a to Q-155-7 (asked at 3a's step-d stop, 101a), quoted byte for byte from the
records file (`common-rules-1118-reconstructed.md` 3bc96f7b, line 1070):

> 125a (Q-155-7, 2026-12-14T20:46:30Z). "Admit all 29, retake (Recommended)": a dated text admits the 29 d|snippet moves of commit 3a (3a-01..05, 07, 08, 11, 12, 13, 15..18, 24, 25, 27, 32..34, 37, 42..47, 51 and s12-blockargs) at their observed outputs (b1/c3a/d/rows.tsv's sha256 forms; 23 toward, 6 away: 3a-15, -18, -24, -25, -27, -37, the first admission of known wrong answers); a paper stage changes the v13 admit list (new B1_LIST_SHA256, reviewed self-test, MANIFEST); then all seven steps retaken on o3a-r4 in a new commit folder (31-row allow file: the two filed rows plus the 29 snippet rows), commit-candidate, backup. Any drift of 3a-24/3a-37's RangeError output (stack-depth dependent) at the retake comes back to the owner (Q-155-85). Not taken: "Admit only the 23 toward"; "Hold 3a for a redesign".

**What this text does.** It names the 29 `d|snippet` rows 125a admits, each at its observed output at commit 3a (o3a-r4
5f29310f, first taking `b1/c3a/d`, c3a-d stop=58) in the sha256 form check-step-v13.py writes (`sha256:` and the SHA-256 of
the normalised `snippets/<name>.out.txt`; check-step-v13.py L392-394), against the reference's answer, which for each of
the 29 equals commit 2's (b1/c2r/d). Section 2 is the block `mk-admit-v13.py` reads (v13 fix 8): each row becomes one
`admit-v13.tsv` row `d TAB <key> TAB exact:<reference answer> TAB exact:<answer at 3a> TAB <this file>:<line> (125a; <direction>)`.
Nothing else is admitted.

## 1. The 29 keys (23 toward, 6 away)

Readable answers are the snippet outputs' first line after `=> ` (each output ends `# exit=0` at both commits);
`s12-blockargs` prints ten rows, of which one moves. "Direction" is design-3a 5.2's column against commit 2 (rb2b/design-3a.md
1777c696; s12-blockargs: L1028). "Expected" is the development expected value: rb6a/snippets-3a-expected-117a.tsv 98e39d8a
for the 3a rows, b1/c3a/expected-snippets-3a-dev.tsv c23823b0 L14 for s12-blockargs; every observed 3a answer equals it.
The sha256 columns name the row's line in that rows.tsv.

| # | key | commit 2 (= reference) | 3a | sha256 at commit 2 (b1/c2r/d/rows.tsv) | sha256 at 3a (b1/c3a/d/rows.tsv) | direction; source | expected |
|---|---|---|---|---|---|---|---|
| 1 | `d\|snippet\|3a-01-y04` | `undefined:function` | `function:function` | `sha256:787e0b3652ed1f81e8b2138f87f9de58785eabac69c0587809ce26c5b3ab17a5` (L258) | `sha256:7e59f4226f7699add093537bde16c854a082ef442f1406b0149c0f27246c22fb` (L258) | toward; 5.2 | DECISIVE `function:function`; equal |
| 2 | `d\|snippet\|3a-02-y04-indirect` | `undefined:function` | `function:function` | `sha256:9045c7e57681d242ca89f624348e99a7357c0ae27a81cd4a5683b36a4c83a453` (L259) | `sha256:6ae0bcdffe3763577aaf6739df1a3e48e2163b78da36ef269705ce370e9ac0f9` (L259) | toward; 5.2 | EXPECT `function:function`; equal |
| 3 | `d\|snippet\|3a-03-y04-direct-top` | `undefined:function` | `function:function` | `sha256:226f66e7858dfd145aa44ef352ef1a87435746f8c9b0891a25732ea37ac399c0` (L260) | `sha256:2fcd4da5475d111a14df539e5241065b09528bacb5199c9e1935b2176ba9dd7a` (L260) | toward; 5.2 | EXPECT `function:function`; equal |
| 4 | `d\|snippet\|3a-04-y04-args` | `undefined:function` | `function:function` | `sha256:fd8ed2d6e7b20899b4dd80e7e1c71c289ef43edfe732e95240af22c2058bf0cd` (L261) | `sha256:8beffc1feead430bab55f690e18c50238b0dead10887fc3cf329beda049c2607` (L261) | toward; 5.2 | EXPECT `function:function`; equal |
| 5 | `d\|snippet\|3a-05-y04-outer-reads` | `undefined\|undefined:function` | `object\|function:function` | `sha256:defb07dd374efb942fed341d833ccf5a39a8a714291342fddf4167470e8a06aa` (L262) | `sha256:0a7e9dc21f4fe182395df4004b50505784f5a6b808cdb86e2d0273ee8d1ca41b` (L262) | toward; 5.2 | EXPECT `object\|function:function`; equal |
| 6 | `d\|snippet\|3a-07-y04-eval-in-h` | `undefined:function` | `function:function` | `sha256:c130c4d7d58a1f7c1f4c730cc80e694a7b9b7866df74fa4bf534a7c8fab75e08` (L264) | `sha256:441d6da06e882157de13300c8f01787740ba246d7f68923be12cb7f6ccf37f4d` (L264) | toward; 5.2 | EXPECT `function:function`; equal |
| 7 | `d\|snippet\|3a-08-y04-g-no-eval` | `undefined:function` | `function:function` | `sha256:83f0feb46fa4f405bc97f43fa3c7ecdff80af6ee9ddd1f02306843bb3781595a` (L265) | `sha256:1aba5e84d9e2e8ad21ecf2d29f56ed044529a34c31e2aed407c136ef1738c8b6` (L265) | toward; 5.2 | EXPECT `function:function`; equal |
| 8 | `d\|snippet\|3a-11-arrow-write-before` | `function\|object` | `function\|number` | `sha256:95fed0b005a64c564011d0ed53ec7e2a6afff2738724d17b66f0f5e8b6c2092b` (L268) | `sha256:cf031ff330b01d20885f8a52fcdbd6375663457fc8052633b794efd423ceb2fb` (L268) | toward; 5.2 | EXPECT `function\|number`; equal |
| 9 | `d\|snippet\|3a-12-nonsimple-param-closure` | `function\|function` | `object\|function` | `sha256:87303504b4d3437b1d04f4eadb225e3fdce0ef3eb17ee6f2de3fb1ab7cfaa1db` (L269) | `sha256:433826fb137f0b697539749184dd942e1f3cb3fe557e764192c70543333f2ff4` (L269) | toward; 5.2 | EXPECT `object\|function`; equal |
| 10 | `d\|snippet\|3a-13-arrow-before-after` | `undefined\|function` | `object\|function` | `sha256:a0037be6acd8429515f10d0ed9426a9fc018fe68145eca07bcff38cb1992e978` (L270) | `sha256:b98679e52039c2a0a58a501f10b3012d3864f3f962345139e19d87d6aa684abe` (L270) | toward; 5.2 | DECISIVE `object\|function`; equal |
| 11 | `d\|snippet\|3a-15-escape-closure` | `function` | `object` | `sha256:4cab9b7ece1890742aff6ce330259796b0663d55928cf0919bbfd4768381c525` (L272) | `sha256:76872295b0227262db61817f8161ca6f1392221fc709e858f993de9e7a6ec4f4` (L272) | away (RS2 escape (residual, 77a)); 5.2 | EXPECT `object`; equal |
| 12 | `d\|snippet\|3a-16-arrow-eval-var-local` | `2:2` | `2:1` | `sha256:5872b6d2b4306f342236093fe1732e804392422a56b148c80563a065b537187c` (L273) | `sha256:8ea7143041092d20144f186bdb149216fce0e66e319b52c3a6bff5f3a9faf364` (L273) | toward; 5.2 | DECISIVE `2:1`; equal |
| 13 | `d\|snippet\|3a-17-arrow-eval-arguments` | `number:number` | `number:object` | `sha256:3a874c5a7bd7364cd3f95d0e438571bd50b3bd37ce7e5167ce505f61bedb87a4` (L274) | `sha256:e867cfb54b1408568b1af21550218e6d81a96930f084b3c96740ac9743ac7bcc` (L274) | toward; 5.2 | EXPECT `number:object`; equal |
| 14 | `d\|snippet\|3a-18-arrow-eval-closure` | `3:number` | `ReferenceError:undefined` | `sha256:1bf1dc3363b3c30be98457921e9e865019c3c446e8b02d084ff49d03998c8114` (L275) | `sha256:45013c5018bec6f1f9ea8a8b70b112dc91ce3226bdb87e4b99f254cbf83fdce9` (L275) | away (R-3a-1); 5.2 | EXPECT `ReferenceError:undefined`; equal |
| 15 | `d\|snippet\|3a-24-tail-depth` | `function` | `RangeError` | `sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c` (L281) | `sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3` (L281) | away (R-3a-2 (holder clause; DIAG)); 5.2 | DIAG `RangeError`; equal |
| 16 | `d\|snippet\|3a-25-program-walk` | `undefined` | `function` | `sha256:88cd5616b54901af60f343d79ef324e60b9a44df7afdc6a16480636be7589d13` (L282) | `sha256:652e8b6ad5f7e6b5182e9fdd9b1706374405ea6213e784b0757f40f3dcc77ac4` (L282) | away (program-scope walk (residual, 77a)); 5.2 | EXPECT `function`; equal |
| 17 | `d\|snippet\|3a-27-program-walk-tail` | `undefined` | `function` | `sha256:00ca676569e5c7bc053a1bba858a0e11de2d188b38f624daab0c530260e33f43` (L284) | `sha256:1aaa3bf1a16626d9fd36c29deba33c9d8505d2019b870ae6e4ea889a937bc7ca` (L284) | away (program-scope walk tail (residual, 77a)); 5.2 | EXPECT `function`; equal |
| 18 | `d\|snippet\|3a-32-arrow-eval-shadowed` | `2:2` | `2:1` | `sha256:aee86fb75a6d7728f9415f2354cce1d2726c20134ed7b726ebcc3fe371da8266` (L289) | `sha256:cbb68873d66255441a6928cadd26493c0862e847b7a9aa9c0b55c7d7c5a8b0e9` (L289) | toward; 5.2 | EXPECT `2:1`; equal |
| 19 | `d\|snippet\|3a-33-holder-own-eval` | `undefined\|function` | `object\|function` | `sha256:dfaa7b837aeb61c8887eeaf63cb4db60051d90c727b4ae4b6097a23a76acc40f` (L290) | `sha256:f68ed3a55df42a597c303595d3713fc0e52ba663f7c7ae66fcfb1bc4b46bcfc1` (L290) | toward; 5.2 | EXPECT `object\|function`; equal |
| 20 | `d\|snippet\|3a-34-arrow-param-closure` | `object\|undefined` | `object\|function` | `sha256:045fd37a02a47a8bb20c11c117e2d57b2dd83c441da30d05c0d05a2461f82d5d` (L291) | `sha256:f4253b6a04bf15263de34f66fc65b1bacc41683ced42ccd40acb6355c7a18a59` (L291) | toward; 5.2 | EXPECT `object\|function`; equal |
| 21 | `d\|snippet\|3a-37-arrow-tail-depth` | `0` | `RangeError` | `sha256:fdc6d93f7d9bf697abe804ec2117d9326d753a33b84364ba5486bb8b4ac0e4b1` (L294) | `sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864` (L294) | away (R-3a-2 (rule-(b) clause; DIAG)); 5.2 | DIAG `RangeError`; equal |
| 22 | `d\|snippet\|3a-42-holder-under-arrow-eval` | `undefined\|function` | `number\|function` | `sha256:cff85eaefcd645775cee886a538f3ac56bf8e17540fa42abef67959886aa9894` (L299) | `sha256:20c70777ac4fb840a9e86d40c04534a71d0200b2f443515d2b5fcaaf0c0662bf` (L299) | toward; 5.2 | EXPECT `number\|function`; equal |
| 23 | `d\|snippet\|3a-43-arrow-eval-reads-past-holder` | `undefined\|number` | `number\|number` | `sha256:7a6f88f2da151b6dd0974df4b1a9f10b0780ba48cb61b4607a65e77a879adf03` (L300) | `sha256:b957be9efa5bb25342e34381bfd339ed8d93c8e8526d244f8b99a7f059dbab87` (L300) | toward; 5.2 | EXPECT `number\|number`; equal |
| 24 | `d\|snippet\|3a-44-holder-param-eval` | `undefined\|undefined` | `number\|function` | `sha256:dd93e6f7147fa3ff53a61985bdbc83545c76bb6e440724adcd27051279c1c9fd` (L301) | `sha256:a38ecf4c4174f04593e67f66f43dc22caaa2db2c347a640a382f646a91601847` (L301) | toward; 5.2 | EXPECT `number\|function`; equal |
| 25 | `d\|snippet\|3a-45-arrow-eval-arguments-with` | `number\|number` | `number\|object` | `sha256:88688240f8fa099c77199174d19dfa1f49d5de44180510acce258271c82dbe84` (L302) | `sha256:c10162f2dda4521d3e3a2b14abd985464e105d38499fd3240393df0867f6de1c` (L302) | toward; 5.2 | EXPECT `number\|object`; equal |
| 26 | `d\|snippet\|3a-46-holder-with-read` | `object` | `function` | `sha256:8b1ff9860159c7380513e9930697f627141f958d0cc02fc224eaf51824481398` (L303) | `sha256:64f95aa28ec731168c17a30547842dcc06abc5f677ce63c494a19edfd021082e` (L303) | toward; 5.2 | EXPECT `function`; equal |
| 27 | `d\|snippet\|3a-47-arrow-eval-var-with` | `1\|1` | `1\|0` | `sha256:ec11b50f853af27c09b28d5cf6adecb1812699c2ac675f3bda9d237c45bcc6cd` (L304) | `sha256:e431650dd76aedac00cfe8fe943bf17f577769b277834ed4b738228d4c73bef1` (L304) | toward; 5.2 | EXPECT `1\|0`; equal |
| 28 | `d\|snippet\|3a-51-eval-arrow-in-holder` | `undefined\|function` | `object\|function` | `sha256:87831fc5d6827b31b77dbfbb35ae5bd351b04fc71abb029fb2fe4bc2d6e41d61` (L308) | `sha256:074402944cfaa154e3b6068b2118127a37c3f7f7c270be10c9fcd0cb415de929` (L308) | toward; 5.2 | EXPECT `object\|function`; equal |
| 29 | `d\|snippet\|s12-blockargs` | row ba-arrow-non-simple-after `THROWS TypeError` (its 9 other rows unchanged) | row ba-arrow-non-simple-after `function\|fn` | `sha256:3ef0e9f6ef5f5967719198d1117f5924bd7d1aaa2a6c815b73c3d5f5ed4dc6b6` (L336) | `sha256:972912a8dbaa116e84ec4bc0ccfe579dc6918387fe7de8e266bd74bdd21bedc5` (L336) | toward; design-3a L1028 (K1, K14) | EXPECT `function\|fn` (c23823b0 L14); equal |

Away (6): 3a-15, 3a-18, 3a-24, 3a-25, 3a-27, 3a-37, known wrong answers (or, for 3a-24 and 3a-37, a resource-limit answer
the edition does not set) carried to 3b or later engine work under 77a and 103a; 125a calls their admission "the first
admission of known wrong answers" (79a admitted edition answers only). Toward (23): the 22 of 3a's own and s12-blockargs's
row. 3a-44's commit-2 answer was guessed `undefined|function` in 5.2; commit 2 printed `undefined|undefined` (both b1/c2r and
the reference), and that observed answer is the one admitted from.

## 2. The rows mk-admit-v13.py reads

One row per key: key, reference answer (= commit 2's), answer at 3a, direction; TAB-separated; nothing else in the block.

```admit-125a
d|snippet|3a-01-y04	sha256:787e0b3652ed1f81e8b2138f87f9de58785eabac69c0587809ce26c5b3ab17a5	sha256:7e59f4226f7699add093537bde16c854a082ef442f1406b0149c0f27246c22fb	toward
d|snippet|3a-02-y04-indirect	sha256:9045c7e57681d242ca89f624348e99a7357c0ae27a81cd4a5683b36a4c83a453	sha256:6ae0bcdffe3763577aaf6739df1a3e48e2163b78da36ef269705ce370e9ac0f9	toward
d|snippet|3a-03-y04-direct-top	sha256:226f66e7858dfd145aa44ef352ef1a87435746f8c9b0891a25732ea37ac399c0	sha256:2fcd4da5475d111a14df539e5241065b09528bacb5199c9e1935b2176ba9dd7a	toward
d|snippet|3a-04-y04-args	sha256:fd8ed2d6e7b20899b4dd80e7e1c71c289ef43edfe732e95240af22c2058bf0cd	sha256:8beffc1feead430bab55f690e18c50238b0dead10887fc3cf329beda049c2607	toward
d|snippet|3a-05-y04-outer-reads	sha256:defb07dd374efb942fed341d833ccf5a39a8a714291342fddf4167470e8a06aa	sha256:0a7e9dc21f4fe182395df4004b50505784f5a6b808cdb86e2d0273ee8d1ca41b	toward
d|snippet|3a-07-y04-eval-in-h	sha256:c130c4d7d58a1f7c1f4c730cc80e694a7b9b7866df74fa4bf534a7c8fab75e08	sha256:441d6da06e882157de13300c8f01787740ba246d7f68923be12cb7f6ccf37f4d	toward
d|snippet|3a-08-y04-g-no-eval	sha256:83f0feb46fa4f405bc97f43fa3c7ecdff80af6ee9ddd1f02306843bb3781595a	sha256:1aba5e84d9e2e8ad21ecf2d29f56ed044529a34c31e2aed407c136ef1738c8b6	toward
d|snippet|3a-11-arrow-write-before	sha256:95fed0b005a64c564011d0ed53ec7e2a6afff2738724d17b66f0f5e8b6c2092b	sha256:cf031ff330b01d20885f8a52fcdbd6375663457fc8052633b794efd423ceb2fb	toward
d|snippet|3a-12-nonsimple-param-closure	sha256:87303504b4d3437b1d04f4eadb225e3fdce0ef3eb17ee6f2de3fb1ab7cfaa1db	sha256:433826fb137f0b697539749184dd942e1f3cb3fe557e764192c70543333f2ff4	toward
d|snippet|3a-13-arrow-before-after	sha256:a0037be6acd8429515f10d0ed9426a9fc018fe68145eca07bcff38cb1992e978	sha256:b98679e52039c2a0a58a501f10b3012d3864f3f962345139e19d87d6aa684abe	toward
d|snippet|3a-15-escape-closure	sha256:4cab9b7ece1890742aff6ce330259796b0663d55928cf0919bbfd4768381c525	sha256:76872295b0227262db61817f8161ca6f1392221fc709e858f993de9e7a6ec4f4	away
d|snippet|3a-16-arrow-eval-var-local	sha256:5872b6d2b4306f342236093fe1732e804392422a56b148c80563a065b537187c	sha256:8ea7143041092d20144f186bdb149216fce0e66e319b52c3a6bff5f3a9faf364	toward
d|snippet|3a-17-arrow-eval-arguments	sha256:3a874c5a7bd7364cd3f95d0e438571bd50b3bd37ce7e5167ce505f61bedb87a4	sha256:e867cfb54b1408568b1af21550218e6d81a96930f084b3c96740ac9743ac7bcc	toward
d|snippet|3a-18-arrow-eval-closure	sha256:1bf1dc3363b3c30be98457921e9e865019c3c446e8b02d084ff49d03998c8114	sha256:45013c5018bec6f1f9ea8a8b70b112dc91ce3226bdb87e4b99f254cbf83fdce9	away
d|snippet|3a-24-tail-depth	sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c	sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3	away
d|snippet|3a-25-program-walk	sha256:88cd5616b54901af60f343d79ef324e60b9a44df7afdc6a16480636be7589d13	sha256:652e8b6ad5f7e6b5182e9fdd9b1706374405ea6213e784b0757f40f3dcc77ac4	away
d|snippet|3a-27-program-walk-tail	sha256:00ca676569e5c7bc053a1bba858a0e11de2d188b38f624daab0c530260e33f43	sha256:1aaa3bf1a16626d9fd36c29deba33c9d8505d2019b870ae6e4ea889a937bc7ca	away
d|snippet|3a-32-arrow-eval-shadowed	sha256:aee86fb75a6d7728f9415f2354cce1d2726c20134ed7b726ebcc3fe371da8266	sha256:cbb68873d66255441a6928cadd26493c0862e847b7a9aa9c0b55c7d7c5a8b0e9	toward
d|snippet|3a-33-holder-own-eval	sha256:dfaa7b837aeb61c8887eeaf63cb4db60051d90c727b4ae4b6097a23a76acc40f	sha256:f68ed3a55df42a597c303595d3713fc0e52ba663f7c7ae66fcfb1bc4b46bcfc1	toward
d|snippet|3a-34-arrow-param-closure	sha256:045fd37a02a47a8bb20c11c117e2d57b2dd83c441da30d05c0d05a2461f82d5d	sha256:f4253b6a04bf15263de34f66fc65b1bacc41683ced42ccd40acb6355c7a18a59	toward
d|snippet|3a-37-arrow-tail-depth	sha256:fdc6d93f7d9bf697abe804ec2117d9326d753a33b84364ba5486bb8b4ac0e4b1	sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864	away
d|snippet|3a-42-holder-under-arrow-eval	sha256:cff85eaefcd645775cee886a538f3ac56bf8e17540fa42abef67959886aa9894	sha256:20c70777ac4fb840a9e86d40c04534a71d0200b2f443515d2b5fcaaf0c0662bf	toward
d|snippet|3a-43-arrow-eval-reads-past-holder	sha256:7a6f88f2da151b6dd0974df4b1a9f10b0780ba48cb61b4607a65e77a879adf03	sha256:b957be9efa5bb25342e34381bfd339ed8d93c8e8526d244f8b99a7f059dbab87	toward
d|snippet|3a-44-holder-param-eval	sha256:dd93e6f7147fa3ff53a61985bdbc83545c76bb6e440724adcd27051279c1c9fd	sha256:a38ecf4c4174f04593e67f66f43dc22caaa2db2c347a640a382f646a91601847	toward
d|snippet|3a-45-arrow-eval-arguments-with	sha256:88688240f8fa099c77199174d19dfa1f49d5de44180510acce258271c82dbe84	sha256:c10162f2dda4521d3e3a2b14abd985464e105d38499fd3240393df0867f6de1c	toward
d|snippet|3a-46-holder-with-read	sha256:8b1ff9860159c7380513e9930697f627141f958d0cc02fc224eaf51824481398	sha256:64f95aa28ec731168c17a30547842dcc06abc5f677ce63c494a19edfd021082e	toward
d|snippet|3a-47-arrow-eval-var-with	sha256:ec11b50f853af27c09b28d5cf6adecb1812699c2ac675f3bda9d237c45bcc6cd	sha256:e431650dd76aedac00cfe8fe943bf17f577769b277834ed4b738228d4c73bef1	toward
d|snippet|3a-51-eval-arrow-in-holder	sha256:87831fc5d6827b31b77dbfbb35ae5bd351b04fc71abb029fb2fe4bc2d6e41d61	sha256:074402944cfaa154e3b6068b2118127a37c3f7f7c270be10c9fcd0cb415de929	toward
d|snippet|s12-blockargs	sha256:3ef0e9f6ef5f5967719198d1117f5924bd7d1aaa2a6c815b73c3d5f5ed4dc6b6	sha256:972912a8dbaa116e84ec4bc0ccfe579dc6918387fe7de8e266bd74bdd21bedc5	toward
```

## 3. 3a-24 and 3a-37: a stack-depth dependent answer

Both print `RangeError` with exit 0 at c3a-dev3 and at c3a-d (byte-equal outputs; 124a's inner try/finally). The answer is a
resource limit (design-3a 5.2: the edition sets none), so it may depend on the stack depth the process reaches. They are
admitted at exactly this output (the sha256 above). Any drift of either output at the retake (another text, an abort, an
exit other than 0) is not admitted by this text: the step stops, and per 125a it comes back to the owner as Q-155-85.

## 4. What it does not do

- It admits only these 29 keys, each at exactly the two answers above (`exact:` on both sides, no glob, no other key; a
  snippet key outside the 29 that moves still stops, as 94a reads; a different output at one of the 29 still stops).
- It changes no reference row: `$REF` (MANIFEST 93158930) and its rows stay as taken; b1/c3a and b1/c2r are not edited.
- It reads no commit id. An `admit-v13.tsv` row is read against the reference at every commit's step d; at commits 1,
  1a and 2 (made) nothing is retaken, and the snippets there equal the reference. A move against the previous commit is
  allowed only by that commit's allow file (98a): at 3a's retake the 31-row allow file 125a names (b1/c3a/allow-prev.txt's
  two rows plus these 29, previous = commit 2's answer, new = 3a's). From 3a on, a later commit that leaves these outputs
  as they are reads them as admitted against the reference and unmoved against its previous commit.
- It is not an allow file and not a design change: design-3a, its amendments and 117a's expected file are not edited.

## 5. Sources (sha256 at writing)

- `common-rules-1118-reconstructed.md (copy b1/notes/v13-fix8-records-3bc96f7b.md)` 3bc96f7b0aaa3916411a4409ad0dcef1957140a7a12e645b582f7bcc45b32e38
- `b1/c3a/d/check-stops.tsv` d02420b1e519d49ba042c3afea006d102449f2b95252e8417081c6eb6533070e
- `b1/c3a/d/rows.tsv` d64562beca2094188b3f80e5e2e16dbff8e2208a28a3bb82388da0699b9c32ad
- `b1/c2r/d/rows.tsv` 8132854ad9135ea602b7001f1eefb7976cb991ea598a8648ea9f9f86fe021a26
- `$REF/d/rows.tsv` 5f04ee368e9a2caa7ecc7cef8fd6cf4efdfc735687c59c4ea78d509ade58a4bc
- `$REF/MANIFEST.sha256` 9315893088c43907d659a70aff5f34f8db1c64279ea1a538ce4c439dd8f523d2
- `b1/c3a/d/hashes.txt` a6f0f6bd936a11dafa5184d5e6e3eadbfc73d477bffc0156bee436b23251f9e7
- `b1/c2r/d/hashes.txt` 4cd2ef8c7ce80d434b91faefa5fea82cc7f0a823a777c565af687b2d6afa95db
- `b1/c3a/readings/d-reading.txt` 76a5ec2058fb7611927258c9ac4e5f41b56c4afa2fdeffec6e34ac598d32e3ea
- `rb2b/design-3a.md` 1777c696ead2ebce85f23b7e42572877e76226a313f23363eaf837fab60c7ed5
- `rb6a/snippets-3a-expected-117a.tsv` 98e39d8a8925fb49a5f9bb834306bcd21071970fd28b115a45c4555d99074cc5
- `b1/c3a/expected-snippets-3a-dev.tsv` c23823b0b7f4114b3a3a7819bd1198aa14013104ece9d7a9d4926f67d8aff944
- `b1/notes/RB-6c-report.md` 74005cde8449ffd894dad720d8ed4e6408e0a0212ae6c6ee703c7fe809f59327
- `b1/c3a/allow-prev.txt` fce74394c51a3db378323cf580326a8844346ce44129221c7dc972d8c920f0bf
