MODULE Psychrometricconstantmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_psychrometricconstant(atmosphericPressure, &
        psychrometricConstant)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: atmosphericPressure
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, PARAMETER :: PSYCHROMETRIC_AT_REFERENCE_PRESSURE = 0.65
        REAL, PARAMETER :: REFERENCE_PRESSURE = 1000.0
        !%%CyML Description Begin%%
        !- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Psychrometric constant
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    !            * Institution: INRAE
    !            * ExtendedDescription: Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10.
    !            * ShortDescription: Psychrometric constant of the air from atmospheric pressure, as STICS computes it identically in calceeq.f90 and calpenman.f90. Reported as PSYCON in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
        !- inputs:
    !            * name: atmosphericPressure
    !                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 1000.0
    !                          ** min : 500
    !                          ** max : 1100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
        !- outputs:
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant; STICS gamma
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param atmosphericPressure : 1000.0
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input atmosphericPressure : 1000.0
    !                                        *** output psychrometricConstant : 0.65 (precision 5)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE *  &
                atmosphericPressure / REFERENCE_PRESSURE
        !%%CyML Compute End%%
    END SUBROUTINE model_psychrometricconstant
    !%%CyML Model End%%

END MODULE
