MODULE Penmanreferenceetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_penmanreferenceet(netRadiation, &
        latentHeat, &
        slopeVapourPressure, &
        psychrometricConstant, &
        saturationDeficit, &
        windSpeed, &
        referenceEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: psychrometricConstant
        REAL, INTENT(IN) :: saturationDeficit
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: referenceEvapotranspiration
        !%%CyML Description Begin%%
        !- Name: PenmanReferenceET -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Penman reference evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    !            * Abstract: Penman reference evapotranspiration, the STICS P_codeetp = 2 path, floored at zero. The aerodynamic term uses the classical Penman (1948) wind function 0.26 * (1 + 0.54 * u2). AgMIP ET2 module code STPXXX. Note that ALPHA does not enter this formulation, so the three protocol ALPHA levels give identical results.
    !            * Institution: INRAE
    !            * ExtendedDescription: 
    !            * ShortDescription: 
        !- inputs:
    !            * name: netRadiation
    !                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 2.2186
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; STICS L
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 2.4655
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS deltat
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 1.0975
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant; STICS gamma
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 0.65
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: saturationDeficit
    !                          ** description : saturation vapour pressure deficit; STICS dsat
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 7.0375
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: windSpeed
    !                          ** description : wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 2.0
    !                          ** min : 0
    !                          ** max : 50
    !                          ** unit : m s-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
        !- outputs:
    !            * name: referenceEvapotranspiration
    !                          ** description : Penman reference evapotranspiration; STICS etpp
    !                          ** variablecategory : rate
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input netRadiation : 2.2186
    !                                        *** input latentHeat : 2.4655
    !                                        *** input slopeVapourPressure : 1.0975
    !                                        *** input psychrometricConstant : 0.65
    !                                        *** input saturationDeficit : 7.0375
    !                                        *** input windSpeed : 2.0
    !                                        *** output referenceEvapotranspiration : 1.9808 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        referenceEvapotranspiration = penman_from_intermediates(netRadiation,  &
                latentHeat, slopeVapourPressure, psychrometricConstant,  &
                saturationDeficit, windSpeed)
        !%%CyML Compute End%%
    END SUBROUTINE model_penmanreferenceet
    !%%CyML Model End%%

    FUNCTION penman_from_intermediates(net_radiation, latent_heat, slope,  &
            psychrometric_constant, saturation_deficit, wind_speed)  &
            RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: net_radiation
        REAL, INTENT(IN) :: latent_heat
        REAL, INTENT(IN) :: slope
        REAL, INTENT(IN) :: psychrometric_constant
        REAL, INTENT(IN) :: saturation_deficit
        REAL, INTENT(IN) :: wind_speed
        REAL:: res_cyml
        res_cyml = net_radiation / latent_heat * slope / (slope +  &
                psychrometric_constant) + (psychrometric_constant / (slope +  &
                psychrometric_constant) * (0.26 * (1.0 + (0.54 * wind_speed)))  &
                * saturation_deficit)
        res_cyml = MAX(res_cyml, 0.0)
        RETURN
    END FUNCTION penman_from_intermediates

END MODULE
