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
        !%%CyML Description Begin%%
        !- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Psychrometric constant
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    !            * Abstract: Psychrometric constant from atmospheric pressure, as STICS computes it identically in calceeq.f90 and calpenman.f90: gamma = 0.65 * P_patm / 1000. Reported as PSYCON in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
    !            * Institution: INRAE
    !            * ExtendedDescription: 
    !            * ShortDescription: 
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
        psychrometricConstant = 0.65 * atmosphericPressure / 1000.0
        !%%CyML Compute End%%
    END SUBROUTINE model_psychrometricconstant
    !%%CyML Model End%%

END MODULE
