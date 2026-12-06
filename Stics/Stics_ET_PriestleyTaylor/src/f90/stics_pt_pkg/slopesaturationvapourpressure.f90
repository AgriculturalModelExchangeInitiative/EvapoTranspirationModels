MODULE Slopesaturationvapourpressuremod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_slopesaturationvapourpressure(meanTemperature, &
        slopeVapourPressure)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(OUT) :: slopeVapourPressure
        !- Name: SlopeSaturationVapourPressure -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Slope of the saturation vapour pressure curve
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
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
        !- outputs:
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
        slopeVapourPressure = tvar(meanTemperature + 0.5) -  &
                tvar(meanTemperature - 0.5)
    END SUBROUTINE model_slopesaturationvapourpressure

    FUNCTION tvar(temperature) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: temperature
        REAL:: res_cyml
        res_cyml = 6.1070 *  ((1.0 + (SQRT(2.0) * SIN(temperature / 3.0 *  &
                (3.14159265 / 180.0)))) ** 8.827)
    END FUNCTION tvar

END MODULE
