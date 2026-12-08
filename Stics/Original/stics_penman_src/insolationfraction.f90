MODULE Insolationfractionmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_insolationfraction(globalRadiation, &
        extraterrestrialRadiation, &
        angstromA, &
        angstromB, &
        insolationFraction)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: extraterrestrialRadiation
        REAL, INTENT(IN) :: angstromA
        REAL, INTENT(IN) :: angstromB
        REAL, INTENT(OUT) :: insolationFraction
        !%%CyML Description Begin%%
        !- Name: InsolationFraction -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Relative insolation fraction
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    !            * Institution: INRAE
    !            * ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
    !            * ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
        !- inputs:
    !            * name: globalRadiation
    !                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 10.0
    !                          ** min : 0
    !                          ** max : 50
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: extraterrestrialRadiation
    !                          ** description : daily extraterrestrial radiation; STICS rgex
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 20.199
    !                          ** min : 0
    !                          ** max : 60
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: angstromA
    !                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.18
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: angstromB
    !                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.62
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
        !- outputs:
    !            * name: insolationFraction
    !                          ** description : relative insolation fraction; STICS fracinsol
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param angstromA : 0.18
    !                          ** param angstromB : 0.62
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input globalRadiation : 10.0
    !                                        *** input extraterrestrialRadiation : 20.199
    !                                        *** output insolationFraction : 0.5082 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        insolationFraction = (globalRadiation / extraterrestrialRadiation -  &
                angstromA) / angstromB
        insolationFraction = MAX(insolationFraction, 0.0)
        insolationFraction = MIN(insolationFraction, 1.0)
        !%%CyML Compute End%%
    END SUBROUTINE model_insolationfraction
    !%%CyML Model End%%

END MODULE
