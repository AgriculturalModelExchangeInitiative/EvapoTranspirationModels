# STICS — evapotranspiration components

AgMIP Wheat ET study 2. STICS registers two potential-evapotranspiration
formulations for this study, and this directory holds **one** Crop2ML package,
`STICS.ET`, containing both.

| | Priestley-Taylor | Penman |
|---|---|---|
| AMEI module code | `STPTXX` | `STPXXX` |
| STICS `P_codeetp` | 4 (`ETP_PT`) | 2 (`ETP_PC`) |
| STICS routine | `calceeq.f90` | `calpenman.f90` |

Both compute what the STICS book calls a **reference potential**
evapotranspiration: a potential ET for a reference canopy, and that canopy is
named -- standard, well-watered grass (`doc/stics_book/Water-balance.Rmd`,
"Background and conceptual framework", and "with reference to the standard
grass evaporation"). The surface is fixed inside the equations, albedo 0.2 in
`calpenman.f90` and 0.20 in `calceeq.f90`, with coefficients calibrated for
it. The crop is introduced afterwards by the crop-coefficient approach of
Brisson (1992): `ketp.f90` l. 73-78 computes `eo = tetp * P_kmax` with an
LAI-dependent form, `P_kmax` being the maximum crop coefficient relative to
that reference, which the book notes depends on which reference ET was used.
So it is the FAO Kc approach, with Penman (1948) as the reference rather than
the FAO-56 Penman-Monteith grass ET0, which specifies another surface (albedo
0.23, height 0.12 m, surface resistance 70 s m-1) that neither formulation
reaches, having no surface resistance. Plant height, LAI and canopy resistance
are therefore not inputs of these modules, which is why the AgMIP ET2 factors
PHTD and LAID cannot act on them. In the study's reporting template they fill
the `ETP` column.

## Six compositions over thirteen units

The package holds one composition per formulation and per phase of the
sensitivity analysis, plus one per formulation reproducing what a STICS run
executes. The `Std` pair is what step 6 asks for, the next pair what step 7
asks for; they share their units, so the two phases run the same code with
different inputs.

| Composition | Units | Phase | Inputs |
|---|---|---|---|
| `SticsPenman` | 7 | step 7, actual weather | TAVD, VPRSD, SRAD, WIND, latitude, day of year, albedo, Angstrom A and B, lambda |
| `SticsPenmanStd` | 2 | step 6, standardized | NETRAD, lambda, SLOPE, VPD, WIND |
| `SticsPriestleyTaylor` | 5 | step 7, actual weather | TAVD, SRAD, albedo, lambda, ALPHA, transmission and longwave coefficients |
| `SticsPriestleyTaylorStd` | 4 | step 6, standardized | NETRAD, lambda, SLOPE, ALPHA |
| `SticsPenmanOriginal` | 8 | evaluation phase | the `SticsPenman` inputs, but gamma comes from pressure rather than from lambda, which becomes an output; `prescribeLatentHeat` and `latentHeatPrescribed` come with it |
| `SticsPriestleyTaylorOriginal` | 5 | evaluation phase | the `SticsPriestleyTaylor` inputs, plus pressure |

None of the six takes a psychrometric constant as an input; all six return
it. What differs is where gamma comes from. The four exercise compositions
derive it from lambda, which the protocol pairs with it level by level, so
lambda is their input. The two `Original` ones derive it from the station
pressure, as STICS does, so the pressure is their input. The pressure
therefore does not stand in for lambda in any equation: it stands in for it as
the input gamma is built from.

Lambda itself then parts company between the two `Original` compositions, and
that asymmetry comes from STICS, not from us. In `SticsPenmanOriginal` it
stops being an input and becomes an **output**: `LatentHeatOfVaporization`
computes it from air temperature, as `calpenman.f90` l. 58 does, which is what
the unit's `prescribeLatentHeat` input selects -- leave it false, its default.
In `SticsPriestleyTaylorOriginal` it stays an **input**, exactly as in
`SticsPriestleyTaylor`; only its default changes, to the 2.5 that
`calceeq.f90` l. 35 hard-codes, because that formulation never derives it from
temperature at all.

The thirteen units are `PsychrometricConstant`,
`PsychrometricConstantFromLatentHeat`, `SlopeSaturationVapourPressure`,
`SaturationVapourPressureDeficit`, `LatentHeatOfVaporization`,
`ExtraterrestrialRadiation`, `InsolationFraction`, `NetRadiation`,
`PenmanPotentialET`, `NetRadiationEquilibrium`,
`NetRadiationEquivalentEvaporation`, `EquilibriumEvaporation` and
`PriestleyTaylorPotentialET`.

### The two `Original` compositions

`SticsPenmanOriginal` and `SticsPriestleyTaylorOriginal` are the same chains
with the two quantities the protocol prescribes computed instead of imposed.
They exist because the four exercise compositions cannot answer the question
"what would STICS itself have produced here", and because the comparison
against the reference used to rely on Fortran extracted from STICS by hand.

That is what the **evaluation phase** needs. Its reporting template
(`3_Templates/Evaluation/AMEI_ET_template_Daily.txt`) asks for `ETP`, the
daily potential evapotranspiration, from the model as it actually runs -- not
from a protocol treatment in which lambda, the psychrometric constant and the
albedo are imposed levels. These two compositions are therefore the ones to
call then, and the four exercise compositions the ones to call for the
sensitivity analysis. No phase-1 result file comes from these two.

One input has no column in the supplied data: `atmosphericPressure`. The
weather files carry none and the metadata gives only `ELE`, so the evaluation
phase will have to derive the station pressure from the site elevation -- for
instance FAO-56 eqn 7, which yields 1010 mbar at USGA down to 923 mbar at
COCA. That derivation is not in this package, and STICS does not perform it
either: it reads `P_patm` as a station parameter. Only COCA, at 794 m, makes
the difference material -- its gamma is 7.5% below the protocol's 0.648, while
the other six sites stay within 1.3%.

Both call `PsychrometricConstant`, so gamma comes from the station pressure as
`gamma = 0.65 * P_patm / 1000`. `SticsPenmanOriginal` also calls
`LatentHeatOfVaporization`, so the latent heat follows the daily temperature;
leave its `prescribeLatentHeat` false, which is its default.
`SticsPriestleyTaylorOriginal` does not call it, because `calceeq.f90` fixes
the latent heat at 2.5 MJ kg-1 inside the net radiation and never derives it
from temperature -- so `latentHeat` stays an input there, defaulting to 2.5.

What STICS hard-codes stays an input in both, with the STICS value as the
default: 0.18 and 0.62 for Angstrom and 0.2 for the albedo in Penman, 0.20,
0.72 and 0.9504 in Priestley-Taylor. The units are shared with the exercise
compositions, which need those three as treatment factors, and duplicating
eight units to bury six constants would buy nothing.

### What the `Std` compositions do and do not standardize

They take the standardized psychrometric columns — SLOPE, PSYCON, VPD — and
the protocol NETRAD column, so none of the STICS preprocessing is reached. Two
consequences that belong in any report of these runs.

**ALBEDO is inert at step 6, for both formulations.** The NETRAD column was
produced with the albedo held at 0.23 (FAO-56 eqn 38), which is the third of
the three protocol levels, so within a LAMBDA level (Penman) or a
LAMBDA-ALPHA pair (Priestley-Taylor) the `ALB12`, `ALB19` and `ALB23` outputs
are identical by construction. That is coherent rather than a gap: at step 6
the albedo is an upstream quantity and the upstream is what the step
standardizes. The albedo sensitivity of these modules is measured at step 7,
which varies the same 27 treatments. Of the 27 files the naming convention
asks for, 3 differ for Penman and 9 for Priestley-Taylor.

**No unit conversion is left to the caller.** NETRAD goes in as given, in
MJ m-2 d-1: `SticsPenmanStd` divides by the latent heat inside
`PenmanPotentialET`, and `SticsPriestleyTaylorStd` does it in
`NetRadiationEquivalentEvaporation`, which is also where the LAMBDA level
acts. SLOPE and PSYCON may be passed in the protocol's kPa degC-1 without
converting, because they enter only through delt / (delt + gamma), which is
dimensionless — but converting one of the two without the other is wrong.
Penman still needs VPD times 10 and WIND over 86.4.

## Layout

```
Original/
    stics_et_src/              annotated Fortran: GENERATES Stics_ET
    stics_penman.f90           self-contained module, no Crop2ML, no STICS checkout
    stics_priestley_taylor.f90 idem
Stics_ET/
    crop2ml/                   the Crop2ML specification, generated: 12 units, 4 compositions
    src/<target>/              16 code targets, generated
    test/                      per-unit tests, generated
    doc/images/                one call graph per composition
```

## The original is preserved, and it regenerates everything

This is the one thing the STICS contribution carries that the other platforms
in this repository do not, and it is deliberate.

Elsewhere, `Original/` holds raw platform source kept for traceability, and the
Crop2ML specification beside it was produced from it by hand or by an import
whose annotated input was not kept. Here it is kept:
`Original/stics_et_src/` is the annotated Fortran that `cyml -c` reads, and

```
cd Original
cyml -c stics_et_src ../Stics_ET stics
```

regenerates `crop2ml/` completely — the thirteen units, the six compositions,
the CyML algorithms, the shared `tvar` function, and each unit's
`<Parametersets>` and `<Testsets>`. Nothing in `crop2ml/` is hand-written and
nothing is spliced in afterwards. Then `cyml -p Stics_ET <target>` regenerates
`src/` and `test/` for one target.

`RUNBOOK.md` is the step-by-step order to run the whole chain from
`Original/`, with what each step writes and what the result has to be;
`run_testsets.py` beside it runs every unit testset out of `crop2ml/*.xml`
against the generated Python. See `Original/README.md` for the caveats a
regeneration has to know about.

## Verification

| Check | Result |
|---|---|
| `Original/` standalone modules vs compiled STICS library, 4015 site-days | `0.0000E+00` mm/d both formulations |
| Crop2ML components vs compiled STICS library, 2555 site-days | Penman `6.866E-05`, PT `0.000E+00` mm/d |
| Crop2ML Python target vs Fortran target | `1.47e-05` / `4.03e-05` mm/d |
| `SticsPenmanOriginal` and `SticsPriestleyTaylorOriginal` vs `Original/` standalone modules, 3960 cases | PT `0.000E+00`, Penman `1.111E-04` mm/d, all of it the declination table |
| Unit testsets, read from `crop2ml/*.xml` | 22 checks, 0 failures |
| Code targets regenerated | 16/16 |
| ETProject sensitivity driver, 7 sites, 756 treatments | byte-identical across the move to one package and to the lambda/PSYCON pairing |
| ETProject cross-engine, `original` vs `generated`, 7 sites | max `2.359e-04` mm/d over 8 284 248 daily values |
| ETProject `audit_results.py` | dates/template and inactive-factor invariants pass |
| `crop2ml/*.xml` against the Crop2ML DTDs | all valid |

The Penman residual against STICS is entirely the solar declination: STICS
reads a 366-value table, the component recomputes it from the formula that
generated that table. Whether the component should carry the table instead is
an open question for the group.

`1.47e-05` / `4.03e-05` is single-precision Fortran against float64 Python, not
an algorithmic difference.

The two comparisons against the compiled STICS library were run before the
internal constants were given names (`STEFAN_BOLTZMANN_DAILY`, `BRUNT_A` and
so on). That change was verified to leave every unit testset and every
composition result unchanged to the digit, but the library comparison itself
was not re-run after it.

No composition takes a psychrometric constant any more, and the four
exercise ones take no atmospheric pressure either; all six return gamma as an
output. The protocol varies the latent heat and prescribes the psychrometric
constant that goes with each level, and STICS cannot follow: its
`gamma = 0.65 * P_patm / 1000` lumps a fixed latent heat into the 0.65, so
varying lambda while deriving gamma from pressure moves lambda in one equation
and leaves it frozen in the other. The annotated source already called that a
known internal inconsistency of the formulation. The two full compositions now
call `PsychrometricConstantFromLatentHeat`, which returns the protocol's
0.648 / 0.637 / 0.653 mbar degC-1 for its three latent-heat levels and -1 for
anything else, so a caller that has left the exercise -- by letting
`LatentHeatOfVaporization` compute the latent heat from the daily temperature,
say -- sees it at once instead of getting a plausible gamma. `PsychrometricConstant`,
the faithful translation of `calceeq.f90` and `calpenman.f90`, stays in the
package with its testset and is what the two `Original` compositions call.
The two standardised compositions took `latentHeat` and `psychrometricConstant`
as two unrelated inputs, so a caller could pair a lambda level with another
level's PSYCON and nothing would have said so; they now derive gamma from
lambda like the full ones. PSYCON is a treatment factor and not a column of the
standardised weather file, so taking it as an input also suggested it came from
the data, which it never did. Removing the pressure cost
nothing numerically: the driver used to invert gamma into a pressure so that
`PsychrometricConstant` could rebuild it unchanged, an exact round trip whose
only purpose was to cross an interface, and which fabricated a pressure
matching no real station.

The AgMIP sensitivity driver that turns this package into the protocol's 27
treatments per site lives outside this repository, in
`modulostics/ETProject/sensitivity`: `run_sensitivity.py` reads the WTH files
and `crop2ml_bridge.f90` calls the generated components. It was written against
the former `stics_pt_pkg` / `stics_penman_pkg` pair and has been repointed at
`Stics_ET`, with its standardized modes now calling `SticsPenmanStd` and
`SticsPriestleyTaylorStd` rather than assembling units itself. Its published
`results_generated` has been re-run against `Stics_ET`: all 756 daily files,
`annual.csv` and `factor_effects.csv` came out byte-identical to the series
produced from the two old packages, so only the manifest changed, and it now
records the 16 `Stics_ET` sources in place of the former 13.
