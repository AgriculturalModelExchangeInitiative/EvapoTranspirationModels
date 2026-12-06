# STICS ET0 / ETp — original sources

AgMIP Wheat ET study 2. Module codes `STPXXX` (Penman) and `STPTXX`
(Priestley-Taylor), STICS `P_codeetp` 2 and 4.

This directory holds **two different originals**, for two different purposes.

## 1. `stics_penman_src/` and `stics_pt_src/` — what generates the Crop2ML components

These are the source of truth. They are STICS Fortran carrying `!%%CyML ...%%`
markers and a structured comment block per unit, and

```
cyml -c stics_penman_src ../Stics_ET_Penman stics
cyml -c stics_pt_src     ../Stics_ET_PriestleyTaylor stics
```

regenerates each package's `crop2ml/` from them **completely** — units,
composition, CyML algorithms, the shared `tvar` function, and each unit's
`<Parametersets>` and `<Testsets>`. Nothing in `crop2ml/` is hand-written and
nothing is spliced in afterwards. `cyml -p <package> <target>` then regenerates
`src/` and `test/`.

Each unit's `* Reference:` line carries the STICS file and line number of the
equation it implements, pinned to a stated STICS commit, so the transcription
can be checked against STICS directly.

Two caveats for anyone regenerating:

- the `- parametersets:` / `- testsets:` comment syntax is **not yet in
  upstream PyCropML**. An unpatched `cyml -c` imports everything else and
  silently writes empty `<Parametersets/>` and `<Testsets/>`, so the per-unit
  tests come out with no assertions and no error. Proposing this syntax to AMEI
  is pending;
- the composition lists its `OutputLink` elements in call-chain order, so the
  outputs do **not** come back with `referenceEvapotranspiration` first. Call
  with keyword arguments, or read the order out of
  `../Stics_ET_*/crop2ml/composition.*.xml`.

## 2. `stics_penman.f90` and `stics_priestley_taylor.f90` — self-contained modules

Standalone extractions of the same two formulations, for anyone who wants to
run the STICS equations without Crop2ML and without a STICS checkout. Each
`use`s nothing but `iso_fortran_env`:

```
gfortran -c stics_priestley_taylor.f90 stics_penman.f90
```

They are **not** what generates the Crop2ML packages, and they are not verbatim
STICS either: the STICS routines take the model's derived state types and write
into them, so they cannot be lifted out and compiled alone.

## What is not here

The verbatim STICS source is not redistributed. STICS is released under
**CeCILL-C** and this repository declares no licence of its own. The two
routines, for reference, are:

| | STICS source |
|---|---|
| Penman | `src/utilities/climate/calpenman.f90` |
| Priestley-Taylor | `src/utilities/climate/calceeq.f90`, function `calceeq` |

## Equivalence with STICS, measured

The standalone modules were driven side by side with the compiled STICS
library — `calpenman` and `calceeq` called directly — over a full year at the
latitudes of the seven study sites plus the equator, both polar circles and a
southern latitude:

```
site-days compared                  : 4015
Penman  max |standalone - STICS|    :   0.0000E+00 mm/d
Priestley-Taylor max |difference|   :   0.0000E+00 mm/d
```

Bit-identical on every day. The Crop2ML components, over 2555 site-days of the
same comparison, give `0.000E+00` mm/d for Priestley-Taylor and `6.866E-05`
mm/d for Penman; that residual is entirely the solar declination, where STICS
reads a 366-value table and the component recomputes it from the formula that
generated that table.

The two originals above are separate hand transcriptions of the same STICS
equations, so their agreement with each other proves nothing. The figures
against STICS executed are what do.
