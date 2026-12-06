MODULE Slopesaturationvapourpressuremod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_slopesaturationvapourpressure(meanTemperature, &
        slopeVapourPressure)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(OUT) :: slopeVapourPressure
        !%%CyML Description Begin%%
        !- Name: SlopeSaturationVapourPressure -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Slope of the saturation vapour pressure curve
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
    !            * Abstract: Slope of the saturation vapour pressure curve. STICS does not use the analytical derivative but a centred finite difference over one degree, delt = tvar(T + 0.5) - tvar(T - 0.5), in calceeq.f90 and calpenman.f90 alike. Reported as SLOPE in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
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
        !- outputs:
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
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
    !                                        *** output slopeVapourPressure : 1.0975 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        slopeVapourPressure = tvar(meanTemperature + 0.5) -  &
                tvar(meanTemperature - 0.5)
        !%%CyML Compute End%%
    END SUBROUTINE model_slopesaturationvapourpressure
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
