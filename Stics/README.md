# STICS — evapotranspiration components

AgMIP Wheat ET study 2, Phase 1. STICS registers two reference-evapotranspiration
formulations for this study:

| | Priestley-Taylor | Penman |
|---|---|---|
| AMEI module code | `STPTXX` | `STPXXX` |
| STICS `P_codeetp` | 4 (`ETP_PT`) | 2 (`ETP_PC`) |
| Crop2ML id | `STICS.ET.PriestleyTaylor` | `STICS.ET.Penman` |
| Directory | `Stics_ET_PriestleyTaylor/` | `Stics_ET_Penman/` |

Both compute a **potential** evapotranspiration, not a reference-crop ET0:
neither takes plant height, LAI nor a canopy resistance, and STICS names the
result `etpp`. In the study's reporting template they fill the `ETP` column.

## Layout

```
Original/
    stics_penman_src/          annotated Fortran: GENERATES Stics_ET_Penman
    stics_pt_src/              annotated Fortran: GENERATES Stics_ET_PriestleyTaylor
    stics_penman.f90           self-contained module, no Crop2ML, no STICS checkout
    stics_priestley_taylor.f90 idem
Stics_ET_Penman/
    crop2ml/                   the Crop2ML specification, generated, 8 units
    src/<target>/              11 code targets, generated
    test/                      per-unit tests, generated
    doc/
Stics_ET_PriestleyTaylor/      idem, 5 units
```

## The originals are preserved, and they regenerate everything

This is the one thing the STICS contribution carries that the other platforms
in this repository do not, and it is deliberate.

Elsewhere, `Original/` holds raw platform source kept for traceability, and the
Crop2ML specification beside it was produced from it by hand or by an import
whose annotated input was not kept. Here it is kept:
`Original/stics_*_src/` is the annotated Fortran that `cyml -c` reads, and

```
cd Original
cyml -c stics_penman_src ../Stics_ET_Penman stics
cyml -c stics_pt_src     ../Stics_ET_PriestleyTaylor stics
```

regenerates each `crop2ml/` completely — units, composition, CyML algorithms,
the shared `tvar` function, and each unit's `<Parametersets>` and `<Testsets>`.
Nothing in `crop2ml/` is hand-written and nothing is spliced in afterwards.
Then `cyml -p <package> <target>` regenerates `src/` and `test/`.

See `Original/README.md` for the two caveats a regeneration has to know about:
the testset comment syntax is not yet upstream, and the composition's outputs
come back in call-chain order.

## Verification

| Check | Result |
|---|---|
| `Original/` extractions vs compiled STICS library, 4015 site-days | `0.0000E+00` mm/d both modules |
| Crop2ML components vs compiled STICS library, 2555 site-days | Penman `6.866E-05`, PT `0.000E+00` mm/d |
| Crop2ML Python target vs Fortran target | `1.47e-05` / `4.03e-05` mm/d |
| Generated per-unit tests | 16 assertions, 0 failures |
| Code targets regenerated | 22/22 (11 per package) |

The Penman residual against STICS is entirely the solar declination: STICS
reads a 366-value table, the component recomputes it from the formula that
generated that table. Whether the component should carry the table instead is
an open question for the group.

`1.47e-05` / `4.03e-05` is single-precision Fortran against float64 Python, not
an algorithmic difference.
