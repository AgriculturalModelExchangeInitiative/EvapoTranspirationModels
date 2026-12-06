MODULE Saturationvapourpressuredeficitmod
    IMPLICIT NONE
CONTAINS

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
        !- Name: SaturationVapourPressureDeficit -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Saturation vapour pressure deficit
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
    !            * Institution: INRAE
    !            * ExtendedDescription: None
    !            * ShortDescription: None
        !- inputs:
    !            * name: meanTemperature
    !                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** min : -50
    !                          ** max : 60
    !                          ** default : 15.0
    !                          ** unit : degC
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: vapourPressure
    !                          ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** default : 10.0
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
        !- outputs:
    !            * name: saturationDeficit
    !                          ** description : saturation vapour pressure deficit; STICS dsat
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: saturationVapourPressure
    !                          ** description : saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 200
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
        saturationVapourPressure = tvar(meanTemperature)
        saturationDeficit = MAX(saturationVapourPressure - vapourPressure,  &
                0.0)
    END SUBROUTINE model_saturationvapourpressuredeficit

    FUNCTION tvar(temperature) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: temperature
        REAL:: res_cyml
        res_cyml = 6.1070 *  ((1.0 + (SQRT(2.0) * SIN(temperature / 3.0 *  &
                (3.14159265 / 180.0)))) ** 8.827)
    END FUNCTION tvar

END MODULE
