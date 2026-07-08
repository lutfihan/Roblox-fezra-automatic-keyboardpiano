using System;
using System.Collections.Generic;

namespace FezraKeyboardPiano
{
    public class SongPreset
    {
        public string Title { get; set; } = "";
        public string Sheet { get; set; } = "";
        public int DefaultDelayMs { get; set; } = 200;
    }

    public static class SongLibrary
    {
        public static List<SongPreset> GetPresets()
        {
            return new List<SongPreset>
            {
                // --- PHONK CATEGORY ---
                new SongPreset
                {
                    Title = "[Phonk] Dxrk - Rave",
                    DefaultDelayMs = 140,
                    Sheet = "[DP] @ J Z @ x Z @ L [kfa] [Z3] [JDP] @ L @ Z [x@] [HSO] [L!] [JDP] @ J Z @ x Z @ L [kfa] [Z3] [JDP] @ L @ Z [x@] [ZG] x [B$]\n" +
                            "[YE] @ P D @ f D @ S [aur] [D3] [PYE] @ S @ D [f@] [OTW] [S!] [PYE] @ P D @ f D @ S [aur] [D3] [PYE] @ S @ D [f@] [DI] $ f J"
                },
                new SongPreset
                {
                    Title = "[Phonk] INTERWORLD - Metamorphosis",
                    DefaultDelayMs = 150,
                    Sheet = "[qd] [wy] [et] [qd] [wy] [et] [qd] [wy] [et] [qd] [wy] [et]\n" +
                            "[wG] [eT] [ru] [wG] [eT] [ru] [wG] [eT] [ru] [wG] [eT] [ru]\n" +
                            "[ep] [rY] [ti] [ep] [rY] [ti] [ep] [rY] [ti] [ep] [rY] [ti]\n" +
                            "[WO] [ru] [ey] [WO] [ru] [ey] [WO] [ru] [ey] [WO] [ru] [ey]"
                },
                new SongPreset
                {
                    Title = "[Phonk] MoonDeity - Neon Blade",
                    DefaultDelayMs = 130,
                    Sheet = "[qy] [qy] [qy] [qy] [wY] [wY] [wY] [wY] [et] [et] [et] [et] [qY] [qY] [qY] [qY]\n" +
                            "[qy] [qy] [qy] [qy] [wY] [wY] [wY] [wY] [et] [et] [et] [et] [qY] [qY] [qY] [qY]\n" +
                            "[yi] u y t [yu] i y [tu] [yi] u y t [yu] i y [tu]\n" +
                            "[Yo] i Y t [Yo] i Y [to] [Yo] i Y t [Yo] i Y [to]"
                },
                new SongPreset
                {
                    Title = "[Phonk] Hensonn - Sahara",
                    DefaultDelayMs = 140,
                    Sheet = "[qu] y [eu] [wy] [qu] y [eu] [wy] [qu] y [eu] [wy] [qu] y [eu] [wy]\n" +
                            "[wI] y [rI] [wy] [wI] y [rI] [wy] [wI] y [rI] [wy] [wI] y [rI] [wy]\n" +
                            "[eo] u [to] [eu] [eo] u [to] [eu] [eo] u [to] [eu] [eo] u [to] [eu]\n" +
                            "[wI] y [rI] [wy] [wI] y [rI] [wy] [wI] y [rI] [wy] [wI] y [rI] [wy]"
                },
                new SongPreset
                {
                    Title = "[Phonk] DVRST - Close Eyes",
                    DefaultDelayMs = 160,
                    Sheet = "[qi] o [ep] s [qi] o [ep] s [qi] o [ep] s [qi] o [ep] s\n" +
                            "[wO] p [ra] d [wO] p [ra] d [wO] p [ra] d [wO] p [ra] d\n" +
                            "[ep] s [tf] h [ep] s [tf] h [ep] s [tf] h [ep] s [tf] h\n" +
                            "[wO] p [ra] d [wO] p [ra] d [wO] p [ra] d [wO] p [ra] d"
                },
                new SongPreset
                {
                    Title = "[Phonk/Meme] GigaChad Theme",
                    DefaultDelayMs = 150,
                    Sheet = "[qe] p [qe] p [qe] d s a p [wT] o [wT] o [wT] a p o o\n" +
                            "[ru] p [ru] p [ru] d s a p [eI] o [eI] o [eI] a p o o\n" +
                            "[qe] p [qe] p [qe] d s a p [wT] o [wT] o [wT] a p o o\n" +
                            "[ru] p [ru] p [ru] d s a p [eI] o [eI] o [eI] a p o o"
                },

                // --- MINECRAFT CATEGORY ---
                new SongPreset
                {
                    Title = "[Minecraft] Sweden (C418)",
                    DefaultDelayMs = 280,
                    Sheet = "[30w] $ [5ey] 7 [Q6e] 5 [2eT] [30wr] $ [5eyI] 7 [6eQT] 5 [T2eu] [30wr] $ [5eyI] 7 [6eQT] 5 [T2eu] [30wr] [$p] a [5eyI] 7 y u [6eQT] 5 I p [T2eu] [30wr] d [$a] p [5eyI] 7 y u [6eQT] 5 p I [T2eu] [30wr] [$p] a [I5eyd] 7 [yG] [uf] [6eQTS] 5 [Id] S [T2eup] [30wr] [$a] p [5eyI] 7 y u [6eQT] 5 I p [T2eu] [30wr] [$p] a [5eyI] 7 y u [6eQT] 5 I p [T2eu] [30wr] [$p] a [I5eyd] 7 y u [6eQTS] [5G] I p [T2eu] [7eyI] a p [30ruO] u y [60eT] y u [$9wr] [7y] I p d a p [30ruO] u [yf] [6upTS] d [yf] u [5ryoa]"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Wet Hands (C418)",
                    DefaultDelayMs = 300,
                    Sheet = "80tyuytwqeuout80tyuytwqeuout [a8]0tyuy[st]w[pq]euoutop [a8]0tyuy[dt][fw]q[pe]uoutfh [J^]9q[je][gt]e[sq][d9]^9qet [J^]9[jq]e[gt]e[sq][d9]^9qets [o8]0tyuytw80tyuosf [p-9-d-g]qe[ft][su][oh][jp]9[gq]etudf [g^]9[fq][ge]tj[f80t]ds [d5]79wrw97579wrw8 [J^][j9][hq][ge][ht][ge][hq][j9]8[h0]wt[lu]tw0 [k5][h7][d9][aw][or][d5][a7][o9][yw]r579w9-579wws [o8]wtyuytw8"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Subwoofer Lullaby (C418)",
                    DefaultDelayMs = 260,
                    Sheet = "t [ua] o [ua] t [ua] o [ua] t [ua] o [ua] t [ua] o [ua] [8t] [tua] [8o] [tua] [8t] [rua] [8o] [rua] [8t] [tua] [8o] [tua] [8t] [rua] [8o] [rua] [8ta] s [rud] f w d [ru] a [8ts] [ru] [wo] [rua] [6ea] f [tud] f e h [tu] f [6e] [tud] e [tua] [4qg] f [et] s q p [ets] [5wa] o [ry] f w d [ryu] i [4qg] f [et] s q p [etj] [5wh] [ryf] d w a [ryo] 8 [tah] [8of] [tah] 8 [ruah] [8of] [ruah] 8 [tah] [8of] [tah] 8 [ruah] [8of] [ruah]"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Dry Hands (C418)",
                    DefaultDelayMs = 290,
                    Sheet = "w e u t - u - - w e u t - - w e u t - u - - w e u t - -\n" +
                            "w e u t - u - - w e u t - - w e u t - u - - w e u t - -\n" +
                            "[wp] e u t - [us] a - [wo] [pe] u [td] - - o [wp] e u t - [uf] d -\n" +
                            "[wp] [fe] u [ts] - - s [ws] [ed] [uf] [ts] - - [uf] s d [wp] e u t"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Mice on Venus (C418)",
                    DefaultDelayMs = 250,
                    Sheet = "[8x]---z-[whv]---[igjl]---j-[8x]---z-[6ef]jl--x--[4qg]jl--j--[5wadh]---[5r]---\n" +
                            "[6efjl]---[%Wgl]---[5whl]--j--[4qgjl]---[29gj]--l--[5whk]--h--[29dg]---[qe]---\n" +
                            "[80wh]--f--[4qs]--d--s[6esf]--g-h-[4qf]---[6qd]---sd[sf]e---[18h]--f--[5d]--[0f]--\n" +
                            "[80x]---zl[wh]---z[igl]---j-[8x]---z-[6efjl]---[%Wgl]---[5whl]--j--[4qgl]---[29gj]--l--\n" +
                            "[5whk]--h--[29dg]---[qe]---[8tsfhl]"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Haggstrom (C418)",
                    DefaultDelayMs = 230,
                    Sheet = "w e u t u w e u t w e u t u w e u t w e u t u w e u t w e u t u w e u t\n" +
                            "[wp] e u t [us] a [o0] [pe] u [td] t [wp] e u t [uf] d [wp] [fe] u [ts]\n" +
                            "[s9] [ed] [uf] t u s d [p9] e u t u [h9] e [uf] [ts] u h [d9] [pe] u t u\n" +
                            "[wsp6] e a u [ut] o s a 8 [wuo6]"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Aria Math (C418)",
                    DefaultDelayMs = 180,
                    Sheet = "q u p e u e t i u t\n" +
                            "q u p e u e t i u t\n" +
                            "q u p e u e t i u t\n" +
                            "q u p e u e t i u t\n" +
                            "[qf] u p [ef] u p [ef] p t [ip] [uf] t p\n" +
                            "[qf] u p [ef] u p [ef] t [ip] [up] t\n" +
                            "[qj] [us] p [pj] e f u f [ej] [tj] i [uj] j [tj] j\n" +
                            "[qj] [uj] [jx] p [es] [uf] [es] f t i u j [tf]\n" +
                            "[qj] u p e u e t i u t\n" +
                            "[qj] u p e u e t i u t\n" +
                            "[qh] [ug] p [eg] u e [tf] [id] u [ts]\n" +
                            "[qd] u p e u e t i u t\n" +
                            "[qfl] [ud] [ps] [efl] [ud] [es] [tf] [is] [uf] [ts]\n" +
                            "[qfl] [ud] [ps] [efl] [ud] [es] [tf] [is] [uf] [ts]\n" +
                            "[qj] [us] p [pj] e f u f [ej] [tj] i [uj] j [tj] j\n" +
                            "[qj] [uj] [jx] p [es] [uf] [es] f t i u j [tf]\n" +
                            "[qf] u p [ef] u p [ef] p t [ip] [uf] t p\n" +
                            "[qf] u p [ef] u p [ef] t [ip] [up] t\n" +
                            "[qf] u p [ef] u p [ef] p t [ip] [uf] t p\n" +
                            "[qf] u p [ef] u p [ef] t [ip] [up] t\n" +
                            "[qe] [tu] o [tu] e [tu] o [tu] [6e]"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Danny (C418)",
                    DefaultDelayMs = 210,
                    Sheet = "6 0 e r T r e 0 9 Q T u T e\n" +
                            "6 0 e r T r e 0 9 Q T u T e\n" +
                            "O 0 e r T r [pe] 0 I Q T u T e\n" +
                            "u I O 0 e r T r [ea] S 9 [QI] T u T e\n" +
                            "6 0 e r T r e 0 9 Q T u T e\n" +
                            "6 0 e r T r e 0 9 Q T u T e\n" +
                            "O 0 e r T r [pe] 0 I Q T u T e\n" +
                            "u I O 0 e r T r [ea] S 9 [QI] T u T e"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Pigstep (Lena Raine)",
                    DefaultDelayMs = 170,
                    Sheet = "[qe] p d p [wT] o a o [ru] p d p [eI] o a o\n" +
                            "[qe] p d p [wT] o a o [ru] p d p [eI] o a o"
                },
                new SongPreset
                {
                    Title = "[Minecraft] Cat (C418)",
                    DefaultDelayMs = 150,
                    Sheet = "[6s] f [6s] f [6s] f [5a] d [5a] d [5a] d [4p] s [4p] s [4p] s [5a] d [5a] d [5a] d\n" +
                            "[6s] f [6s] f [6s] f [5a] d [5a] d [5a] d [4p] s [4p] s [4p] s [5a] d [5a] d [5a] d"
                },

                // --- ANIME CATEGORY ---
                new SongPreset
                {
                    Title = "[Anime] Naruto - Sadness and Sorrow",
                    DefaultDelayMs = 280,
                    Sheet = "[sfj] u p a s k j h [sfo] o s d f h [ipd] e y u i s d s [tip] s [oa] [oy]\n" +
                            "[sfj] u p a s k j h [sfo] o s d f h [ipd] e y u i d s [tup] [eti] [eti] [tup] [ryo] [yu] [yo] [tup]"
                },
                new SongPreset
                {
                    Title = "[Anime] Tokyo Ghoul - Unravel",
                    DefaultDelayMs = 170,
                    Sheet = "[ep] s d [tf] g f [wd] s a [qp] s d [ef] g f [wd] s a\n" +
                            "[ep] s d [tf] g f [wd] s a [qp] s d [ef] g f [wd] s a"
                },
                new SongPreset
                {
                    Title = "[Anime] Demon Slayer - Gurenge",
                    DefaultDelayMs = 160,
                    Sheet = "[qp] a [es] f [ed] s [wa] p [wo] p [ep] a [es] f [ed] s [wa] p [wo] p\n" +
                            "[ep] a [es] f [ed] s [wa] p [wo] p [ep] a [es] f [ed] s [wa] p [wo] p"
                },
                new SongPreset
                {
                    Title = "[Anime] Attack on Titan - Guren no Yumiya",
                    DefaultDelayMs = 180,
                    Sheet = "[ep] p p [tf] f f [wd] d d [qp] p p\n" +
                            "[ep] p p [tf] f f [wd] d d [qp] p p"
                },
                new SongPreset
                {
                    Title = "[Anime] Naruto - Blue Bird",
                    DefaultDelayMs = 150,
                    Sheet = "u p a [qps] [0oa] [6up] u p a [9ps] [wad] s d 8 f\n" +
                            "u p a [qps] [0oa] [6up] p f d 9 p f d 5 o o 6 p p\n" +
                            "[4ps] [4oa] [3oa] [6ps] [9s] a o [9p] o [3up] [3uO] u p a"
                },
                new SongPreset
                {
                    Title = "[Anime] Jojo's Bizarre Adventure - Giorno's Theme",
                    DefaultDelayMs = 150,
                    Sheet = "[ep] [ep] d [ep] s [ep] a [ep] p [wo] [wo] p [wo] s [wo] p [wo] o\n" +
                            "[ep] [ep] d [ep] s [ep] a [ep] p [wo] [wo] p [wo] s [wo] p [wo] o"
                },
                new SongPreset
                {
                    Title = "[Anime] Spirited Away - One Summer's Day",
                    DefaultDelayMs = 250,
                    Sheet = "[el] [uk] [pl] [ql] [th] [il] [el] [uk] [pl] [ql] [th] [il]\n" +
                            "[el] [uk] [pl] [ql] [th] [il] [el] [uk] [pl] [ql] [th] [il]"
                },
                new SongPreset
                {
                    Title = "[Anime] Sailor Moon - Moonlight Densetsu",
                    DefaultDelayMs = 180,
                    Sheet = "[et] y [et] y [wt] y [wt] y [qt] y [qt] y [et] y [et] y\n" +
                            "[et] y [et] y [wt] y [wt] y [qt] y [qt] y [et] y [et] y"
                },

                // --- POP & MOVIE CATEGORY ---
                new SongPreset
                {
                    Title = "JVKE - Golden Hour (Main Theme)",
                    DefaultDelayMs = 120,
                    Sheet = "[Gp] [HS] [kf] [LS] [kf] [HS] [Gp] [HS] [kf] [LS] [kf] [HS]\n" +
                            "[fO] [Ha] [kD] [La] [kD] [Ha] [fO] [Ha] [kD] [La] [kD] [Ha]\n" +
                            "[ep] [TS] [sf] [jS] [sf] [TS] [ep] [TS] [sf] [jS] [sf] [TS]\n" +
                            "[Wp] [rS] [df] [hS] [df] [rS] [Wp] [rS] [df] [hS] [df] [rS]"
                },
                new SongPreset
                {
                    Title = "Interstellar - Hans Zimmer (Main Theme)",
                    DefaultDelayMs = 160,
                    Sheet = "u u u u u u [eup] u u [rua] u u u u u [eup] [rua] [tus] [rua] [eup] [rua] [tus]\n" +
                            "u u [rua] u u u u u [eup] u [uf] [tus] u u [rua] u u u u u [eup] [uf] [tus] [rua] [eup] [rua] [tus]\n" +
                            "[qpj] u [ufx] [qpj] u [ufx] [wak] u [ufx] [wak] u [ufx] [esl] u [ufx] [esl] u [ufx]"
                },
                new SongPreset
                {
                    Title = "Für Elise - Beethoven",
                    DefaultDelayMs = 180,
                    Sheet = "f D f D f a d s [p6] 0 e t u p [a3] 0 W u O a [s6] 0 e u\n" +
                            "f D f D f a d s [p6] 0 e t u p [a3] 0 W u s a [p6] 0 e a s d\n" +
                            "[f8] w t o g f [d5] w r i f d [s6] 0 e u d s [a3] 0 u u f u f f x D f D f D f D f D f a d s [p6] 0 e t u p [a3] 0 W u s a [p6]"
                },
                new SongPreset
                {
                    Title = "Pirates of the Caribbean - Main Theme",
                    DefaultDelayMs = 150,
                    Sheet = "e t y y - y u i i - i o u u - y t t y\n" +
                            "e t y y - y u i i - i o u u - y t y\n" +
                            "e t y y - y i o o - o p P P - p o p y\n" +
                            "y u i i - o p y - y i u u - i y u y"
                },
                new SongPreset
                {
                    Title = "River Flows in You - Yiruma",
                    DefaultDelayMs = 220,
                    Sheet = "[el] [uk] [pl] k [ql] [th] [il] g s f\n" +
                            "[el] [uk] [pl] k [ql] [th] [il] g s f\n" +
                            "[el] [uk] l p s k l q s [th] l i s [tg] s\n" +
                            "[of8] [wg] [tsh] f [wd] y o s a\n" +
                            "[es] u p o s d [qf] t i f g\n" +
                            "[8h] w u g f [wd] y a\n" +
                            "[esfl] [uk] l p s k l q s [th] l i s [tg] s\n" +
                            "[of8] [wg] [th] x [wz] [yh] [ox] z l k\n" +
                            "[el] u p"
                },
                new SongPreset
                {
                    Title = "[Pop] Alan Walker - Faded",
                    DefaultDelayMs = 180,
                    Sheet = "[se] s s f [jq] j j h [ft] f f [aw] a a p e s s p s p s d [fq] s s o f t s s s\n" +
                            "[se] s s f [jq] j j h [ft] f f [aw] a a p e s s p s p s d [fq] s s o f t s s s"
                },
                new SongPreset
                {
                    Title = "[Pop] Coldplay - Viva La Vida",
                    DefaultDelayMs = 200,
                    Sheet = "[8t] [8t] [8t] [8t] [5w] [5w] [5w] [5w] [6t] [6t] [6t] [6t] [4t] [4t] [4t] [4t]\n" +
                            "[8t] [8t] [8t] [8t] [5w] [5w] [5w] [5w] [6t] [6t] [6t] [6t] [4t] [4t] [4t] [4t]"
                },
                new SongPreset
                {
                    Title = "[Pop] Billie Eilish - Bad Guy",
                    DefaultDelayMs = 160,
                    Sheet = "5 5 ^ 5 5 5 5 ^ 5 4\n" +
                            "5 5 ^ 5 5 5 5 ^ 5 4\n" +
                            "8 8 ( 8 8 8 8 ( 8 ^ 9 9 Q 9 2 2 2 2"
                },
                new SongPreset
                {
                    Title = "[Pop] Marshmello - Alone",
                    DefaultDelayMs = 140,
                    Sheet = "[8f] 6 8 [6s] [7f] g f d s s f f f s f f g d f s s d f d s f s g s f s s g [1f] [1s] [1f] [1g] [1h] [1g] [1f] [1s]\n" +
                            "s f f f s f f g d f s s d f d s f s g s f s s g [1f] [1s] [1f] [1g] [1h] [1g] [1f] [1s]"
                },
                new SongPreset
                {
                    Title = "[Pop] Lil Nas X - Old Town Road",
                    DefaultDelayMs = 220,
                    Sheet = "[ep] [tf] [wd] [qs] [ep] [tf] [wd] [qs]\n" +
                            "[ep] [tf] [wd] [qs] [ep] [tf] [wd] [qs]"
                },
                new SongPreset
                {
                    Title = "[Pop] Luis Fonsi - Despacito",
                    DefaultDelayMs = 170,
                    Sheet = "s - - a - - p - - u - - p - p - p - o - p - - i - - p - p - p - a -\n" +
                            "s - - o - - s - s - s - d - a - - - -"
                },
                new SongPreset
                {
                    Title = "[Pop] Imagine Dragons - Believer",
                    DefaultDelayMs = 180,
                    Sheet = "[ep] [ep] [ep] s [td] [td] [td] f [wd] [wd] [wd] s [qp] [qp] [qp] s\n" +
                            "[ep] [ep] [ep] s [td] [td] [td] f [wd] [wd] [wd] s [qp] [qp] [qp] s"
                },
                new SongPreset
                {
                    Title = "[Pop] Daft Punk - Get Lucky",
                    DefaultDelayMs = 150,
                    Sheet = "[ep] [et] [ey] [eu] [wt] [wy] [wu] [wi] [qt] [qy] [qu] [qi] [wt] [wy] [wu] [wi]"
                },
                new SongPreset
                {
                    Title = "[Pop] The Weeknd - Blinding Lights",
                    DefaultDelayMs = 130,
                    Sheet = "f f d f g d s p f f d f g d s p\n" +
                            "f f d f g d s p f f d f g d s p"
                },
                new SongPreset
                {
                    Title = "[Pop] Linkin Park - Numb",
                    DefaultDelayMs = 180,
                    Sheet = "[et] y u [et] y u [wt] y u [wt] y u [qt] y u [qt] y u [et] y u [et] y u"
                },
                new SongPreset
                {
                    Title = "[Pop] Tones and I - Dance Monkey",
                    DefaultDelayMs = 140,
                    Sheet = "[ep] s [ep] s [td] f [td] f [wd] s [wd] s [qp] a [qp] a"
                },

                // --- MEMES & CLASSICS CATEGORY ---
                new SongPreset
                {
                    Title = "[Classic] Pachelbel - Canon in D",
                    DefaultDelayMs = 250,
                    Sheet = "[8h] [5g] [6f] [3d] [4s] [1a] [4s] [5d]\n" +
                            "[8h] [5g] [6f] [3d] [4s] [1a] [4s] [5d]"
                },
                new SongPreset
                {
                    Title = "[Classic] Beethoven - Moonlight Sonata",
                    DefaultDelayMs = 200,
                    Sheet = "[et] y u [et] y u [et] y u [et] y u\n" +
                            "[wt] y u [wt] y u [wt] y u [wt] y u\n" +
                            "[qt] y u [qt] y u [qt] y u [qt] y u\n" +
                            "[et] y u [et] y u [et] y u [et] y u"
                },
                new SongPreset
                {
                    Title = "[Meme] Rick Astley - Never Gonna Give You Up",
                    DefaultDelayMs = 150,
                    Sheet = "[h8] w [t0] [qy] [w5] [r9] [t0] y t w\n" +
                            "[h8] w [t0] [qy] [w5] [r9] [t0] y t w\n" +
                            "[h8] w [t0] [qy] [w5] [r9] [t0] y t w"
                },
                new SongPreset
                {
                    Title = "[Meme] Astronomia (Coffin Dance)",
                    DefaultDelayMs = 160,
                    Sheet = "[es] s [es] s [ef] f [ef] f [ed] d [ed] d [eh] h [eh] h\n" +
                            "[ej] j [ej] j [ej] j [ej] j [ej] j [ej] j d s a o\n" +
                            "[qp] - [qp] [qf] [qd] - [qs] q [wa] - [wa] [wa] [wd] - [ws] [wa]\n" +
                            "[ep] - [ep] [el] [ek] l [ek] [el] [ep] - [ep] [el] [ek] l [ek] [el]"
                },
                new SongPreset
                {
                    Title = "[Classic] Tetris Theme",
                    DefaultDelayMs = 170,
                    Sheet = "t o p s p o i i p s o p o i t t p s d g d s p p s o p o i t t"
                },
                new SongPreset
                {
                    Title = "[Classic] Gravity Falls Theme",
                    DefaultDelayMs = 150,
                    Sheet = "g d p d  g d p d  g s p s  g s p s  f s p s  f s p s  f s p s  f s p s\n" +
                            "[qd] [wf] [eg] [rj] [th] [rj] [es]\n" +
                            "[qd] [wf] [eg] [wf] [th] [rj] [th] [eg]\n" +
                            "[eg] [eg] [eg] [rj] [rj] [th] [eg]\n" +
                            "[rj] [rj] [rj] [th] [rj] [th] [eg]\n" +
                            "[eg] [eg] [eg] [rj] [rj] [th] [eg]\n" +
                            "[rj] [rj] [rj] [eL] [eL] [eL]"
                },
                new SongPreset
                {
                    Title = "[Gaming] Super Mario Bros Theme",
                    DefaultDelayMs = 140,
                    Sheet = "[ef] [ef] [ef] [ec] [ef] [gh] [5g]\n" +
                            "f f f d f h [5h] d a s p o i u"
                },
                new SongPreset
                {
                    Title = "[Gaming] The Legend of Zelda Theme",
                    DefaultDelayMs = 190,
                    Sheet = "[8s] [5w] [8s] [8s] [8d] [8f] [8g] [8h] [8h] [8h] [8j] [8k] [8l]\n" +
                            "[8l] [8l] [8k] [8j] [8h] [8g] [8f] [8d] [8s]"
                },
                new SongPreset
                {
                    Title = "[Classic] Mozart - Rondo alla Turca (Turkish March)",
                    DefaultDelayMs = 140,
                    Sheet = "[r0] [e0] [W0] [e0] [6t] 0 e t 0 e t 0\n" +
                            "[y0] [t0] [R0] [t0] [6u] 0 e u 0 e u 0\n" +
                            "[i0] [u0] [Y0] [u0] [6a] p O p a s a p [6O] p a s a p O p [6p]\n" +
                            "[sf] [dg] [fh] [sf] [dg] [fh] [sf] [dg] [fh] [dg] [sf] [ad] [sf]\n" +
                            "[sf] [dg] [fh] [sf] [dg] [fh] [sf] [dg] [fh] [dg] [sf] [ad] [sf]\n" +
                            "[fj] [gl] [hz] [fj] [gl] [hz] [fj] [gl] [hz] [gl] [fj] [dk] [fj]\n" +
                            "[r0] [e0] [W0] [e0] [6t] 0 e t 0 e t 0\n" +
                            "[y0] [t0] [R0] [t0] [6u] 0 e u 0 e u 0\n" +
                            "[i0] [u0] [Y0] [u0] [6a] p O p a s a p [6O] p a s a p O p [6p]"
                },
                new SongPreset
                {
                    Title = "[Classic] Chopin - Nocturne Op.9 No.2",
                    DefaultDelayMs = 240,
                    Sheet = "[8f] [ws] [td] [of] [5g] [wd] [rf] [yg] [6h] [es] [td] [uh] [4j] [eg] [th] [ij]\n" +
                            "[8l] [wf] [tg] [ol] [5k] [wd] [rf] [yk] [6j] [es] [td] [uj] [4h] [eg] [th] [ih]"
                },
                new SongPreset
                {
                    Title = "[Classic] Vivaldi - Spring",
                    DefaultDelayMs = 180,
                    Sheet = "[8t] [8t] [8t] [5w] [8t] [8t] [8t] [5w] [8t] [8y] [8u] [8u] [8u] [8y] [8t] [8t] [8t] [5w]\n" +
                            "[8t] [8t] [8t] [5w] [8t] [8t] [8t] [5w] [8t] [8y] [8u] [8u] [8u] [8y] [8t] [8t] [8t] [5w]"
                },
                new SongPreset
                {
                    Title = "[Gaming] Undertale - Spider Dance",
                    DefaultDelayMs = 130,
                    Sheet = "[et] [et] [wt] [wt] [qt] [qt] [et] [et] [et] [et] [wt] [wt] [qt] [qt] [et] [et]\n" +
                            "[et] [et] [wt] [wt] [qt] [qt] [et] [et] [et] [et] [wt] [wt] [qt] [qt] [et] [et]"
                },
                new SongPreset
                {
                    Title = "[Gaming] Undertale - Hopes and Dreams",
                    DefaultDelayMs = 180,
                    Sheet = "[8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t] [8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t]\n" +
                            "[8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t] [8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t]"
                },
                new SongPreset
                {
                    Title = "[Gaming] Portal - Still Alive",
                    DefaultDelayMs = 190,
                    Sheet = "[8s] [5w] [8s] [8s] [8d] [8f] [8g] [8h] [8s] [5w] [8s] [8s] [8d] [8f] [8g] [8h]\n" +
                            "[8s] [5w] [8s] [8s] [8d] [8f] [8g] [8h] [8s] [5w] [8s] [8s] [8d] [8f] [8g] [8h]"
                },
                new SongPreset
                {
                    Title = "[Gaming] Doom - At Doom's Gate",
                    DefaultDelayMs = 120,
                    Sheet = "[1t] [1t] [8t] [1t] [1t] [7t] [1t] [1t] [6t] [1t] [1t] [5t]\n" +
                            "[1t] [1t] [8t] [1t] [1t] [7t] [1t] [1t] [6t] [1t] [1t] [5t]"
                },
                new SongPreset
                {
                    Title = "[Meme] Megalovania (Fast Version)",
                    DefaultDelayMs = 110,
                    Sheet = "d d l k h g f d f g c c l k h g f d f g x x l k h g f d f g z z l k h g f d f g"
                },
                new SongPreset
                {
                    Title = "[Meme] Darude - Sandstorm",
                    DefaultDelayMs = 100,
                    Sheet = "[ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep]\n" +
                            "[ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep] [ep]"
                },
                new SongPreset
                {
                    Title = "[Classic] Bach - Minuet in G",
                    DefaultDelayMs = 210,
                    Sheet = "[8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t] [8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t]\n" +
                            "[8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t] [8t] [5w] [6t] [3t] [4t] [1t] [4t] [5t]"
                },
                new SongPreset
                {
                    Title = "[Classic] Hadise - Düm Tek Tek",
                    DefaultDelayMs = 150,
                    Sheet = "[et] [et] y u y [et] y [et] [et] y u y [et] y [et] [et] y u y [et] y [et]"
                },
                new SongPreset
                {
                    Title = "[Classic] Barış Manço - Gülpembe",
                    DefaultDelayMs = 180,
                    Sheet = "[ep] s d [tf] g [tf] [wd] s [wa] p [qp] s d [ef] g [ef] [wd] s [wa] p"
                },
                new SongPreset
                {
                    Title = "[Gaming] Ezel Theme (Dizi OST)",
                    DefaultDelayMs = 170,
                    Sheet = "[ep] s d [tf] [eg] [tf] [wd] s a p [qp] s d [ef] [qg] [ef] [wd] s a p"
                },
                new SongPreset
                {
                    Title = "[Classic] Metallica - Nothing Else Matters",
                    DefaultDelayMs = 220,
                    Sheet = "e u i p i u e u i p i u e u i p i u"
                },
                new SongPreset
                {
                    Title = "[Classic] Eiffel 65 - Blue (Da Ba Dee)",
                    DefaultDelayMs = 160,
                    Sheet = "[8D] o d s [wP] y o P [qs] i p [(P] o P d\n" +
                            "[18D] o d s [5wP] y o P [4qs] i p [@(P] o P d\n" +
                            "[18D] o d s [5wP] y o P [4qs] i p [@(P] o P d\n" +
                            "[18D] o d s [5wP] y o P [4qp] t i [@(o] t i [@(o] i o p"
                }
            };
        }
    }
}
