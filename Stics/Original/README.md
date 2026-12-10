# STICS ET0 / ETp — original sources

AgMIP Wheat ET study 2. Module codes `STPXXX` (Penman) and `STPTXX`
(Priestley-Taylor), STICS `P_codeetp` 2 and 4.

This directory holds **two different originals**, for two different purposes.

## 1. `stics_et_src/` — what generates the Crop2ML package

This is the source of truth. It is STICS Fortran carrying `!%%CyML ...%%`
markers and a structured comment block per unit, and

```
cyml -c stics_et_src ../Stics_ET stics
```

regenerates `../Stics_ET/crop2ml/` from it **completely** — the thirteen units,
the six compositions, the CyML algorithms, the shared `tvar` function, and
each unit's `<Parametersets>` and `<Testsets>`. Nothing in `crop2ml/` is
hand-written and nothing is spliced in afterwards. `cyml -p Stics_ET <target>`
then regenerates `src/` and `test/` for one of the sixteen targets.

One directory, one package: the `ModelID:` annotation in the six
`Stics*Component.f90` files names it, `STICS.ET`, and every file of the source
must agree on it. A source declaring two different packages is refused with a
message naming both, rather than silently building whichever the filesystem
listed first.

Each unit's `* Reference:` line carries the STICS file and line number of the
equation it implements, pinned to a stated STICS commit, so the transcription
can be checked against STICS directly.

Three caveats for anyone regenerating:

- the `- parametersets:` / `- testsets:` comment syntax is **not yet in
  upstream PyCropML**. An unpatched `cyml -c` imports everything else and
  silently writes empty `<Parametersets/>` and `<Testsets/>`, so the per-unit
  tests come out with no assertions and no error. Proposing this syntax to
  AMEI is pending;
- the compositions list their `OutputLink` elements in call-chain order, so
  the outputs do **not** come back with `potentialEvapotranspiration` first.
  Call with keyword arguments, or read the order out of
  `../Stics_ET/crop2ml/composition.*.xml`;
- a `REAL, PARAMETER` declaration that the compute block never uses is
  dropped without a word — `cyml -c` exits 0 and nothing reaches the `.pyx` or
  the XML. The internal constants here are all used; if you add one and it
  seems to vanish, check the spelling at its point of use.

### Internal constants are named, exposed ones are arguments

Numbers that STICS writes inline and that nothing outside the equation should
change are declared as named `REAL, PARAMETER` constants in the declaration
block — `STEFAN_BOLTZMANN_DAILY`, `BRUNT_A`, `WIND_FUNCTION_OFFSET`, `PI` and
so on. Numbers that a user or the study's factorial design has to be able to
set stay `INTENT(IN)` arguments annotated `** inputtype : parameter`, with
their STICS value in `** default :` and in the unit's `<Parameterset>`:
`albedo`, `latentHeat`, `angstromA`, `angstromB`, `transmissionCoefficient`,
`netLongwaveConstant`. A Fortran `parameter` cannot be a dummy argument, and
making one of these a named constant would remove it from the interface — for
`albedo` and `latentHeat` that would silence two of the study's three factors.

Three of those exposed parameters restore something STICS itself has lost.
`P_albedo` and `P_aangst` / `P_bangst` are declared and read as station
parameters, yet `calceeq.f90` l. 29 hard-codes `alb = 0.20` under a comment
reading `! P_albedo`, and `calpenman.f90` l. 60 hard-codes `0.18` and `0.62`
where `ratmo.f90` l. 42 uses `P_aangst` and `P_bangst` for the same formula.

## 2. `stics_penman.f90` and `stics_priestley_taylor.f90` — self-contained modules

Standalone extractions of the same two formulations, for anyone who wants to
run the STICS equations without Crop2ML and without a STICS checkout. Each
`use`s nothing but `iso_fortran_env`:

```
gfortran -c stics_priestley_taylor.f90 stics_penman.f90
```

They are **not** what generates the Crop2ML package, and they are not verbatim
STICS either: the STICS routines take the model's derived state types and
write into them, so they cannot be lifted out and compiled alone.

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

`PsychrometricConstantFromLatentHeat` is not a translation of STICS and is not
meant to be one. STICS has no such routine: it derives gamma from the station
pressure, with a 0.65 that already lumps in a fixed latent heat. That is why it
cannot serve an exercise which varies the latent heat, and why this unit returns
the protocol's own three values instead of computing anything. It answers -1 for
any other latent heat, so a run that has drifted out of the exercise says so.
`PsychrometricConstant` is still here, still tested, still the faithful
translation, and it is what `SticsPenmanOriginal` and
`SticsPriestleyTaylorOriginal` call: those two compositions are the exercise
chains with gamma derived from the station pressure and, for Penman, the latent
heat derived from the daily temperature by `LatentHeatOfVaporization`. They
reproduce a STICS run rather than a protocol treatment, and nothing in the
exercise results comes from them.

Both comparisons predate the naming of the internal constants. That change was
verified to leave every unit testset and every composition result unchanged to
the digit, but the library comparison itself was not re-run after it.

The two originals above are separate hand transcriptions of the same STICS
equations, so their agreement with each other proves nothing.
