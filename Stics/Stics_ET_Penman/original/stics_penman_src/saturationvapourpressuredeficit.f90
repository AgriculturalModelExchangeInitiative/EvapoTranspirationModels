MODULE Saturationvapourpressuredeficitmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_saturationvapourpressuredeficit(meanTemperature, &
        vapourPressure, &
        saturationDeficit, &
        saturationVapourPressure)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: vapourPressure
        REAL, INTENT(OUT) :: saturationDeficit
        REAL, INTENT(OUT) :: saturationVapourPressure
        !%%CyML Description Begin%%
        !- Name: SaturationVapourPressureDeficit -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Saturation vapour pressure deficit
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
    !            * Abstract: Vapour pressure deficit of the air, floored at zero. STICS function get_dsat, climate_utils.f90. Reported as VPD in the AgMIP ET2 protocol, there in kPa (divide this output by 10).
    !            * Institution: INRAE
    !            * ExtendedDescription: 
    !            * ShortDescription: 
        !- inputs:
    !            * name: meanTemperature
    !                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 15.0
    !                          ** min : -50
    !                          ** max : 60
    !                          ** unit : degC
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: vapourPressure
    !                          ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 10.0
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
        !- outputs:
    !            * name: saturationDeficit
    !                          ** description : saturation vapour pressure deficit; STICS dsat
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: saturationVapourPressure
    !                          ** description : saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 200
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input meanTemperature : 15.0
    !                                        *** input vapourPressure : 10.0
    !                                        *** output saturationDeficit : 7.0375 (precision 4)
    !                                        *** output saturationVapourPressure : 17.0375 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        saturationVapourPressure = tvar(meanTemperature)
        saturationDeficit = MAX(saturationVapourPressure - vapourPressure,  &
                0.0)
        !%%CyML Compute End%%
    END SUBROUTINE model_saturationvapourpressuredeficit
    !%%CyML Model End%%

    FUNCTION tvar(temperature) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: temperature
        REAL:: res_cyml
        res_cyml = 6.1070 *  ((1.0 + (SQRT(2.0) * SIN(temperature / 3.0 *  &
                (3.14159265 / 180.0)))) ** 8.827)
        RETURN
    END FUNCTION tvar

END MODULE
