MODULE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_penmanpotentialet(netRadiation, &
        latentHeat, &
        slopeVapourPressure, &
        psychrometricConstant, &
        saturationDeficit, &
        windSpeed, &
        potentialEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: psychrometricConstant
        REAL, INTENT(IN) :: saturationDeficit
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: PenmanPotentialET -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Penman potential evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX.
    !            * ShortDescription: Penman potential evapotranspiration, the STICS P_codeetp = 2 path, floored at zero. AgMIP ET2 module code STPXXX.
        !- inputs:
    !            * name: netRadiation
    !                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -20
    !                          ** max : 40
    !                          ** default : 2.2186
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; STICS L
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 2
    !                          ** max : 3
    !                          ** default : 2.4655
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS deltat
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** default : 1.0975
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant; STICS gamma
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** default : 0.65
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: saturationDeficit
    !                          ** description : saturation vapour pressure deficit; STICS dsat
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** default : 7.0375
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: windSpeed
    !                          ** description : wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 50
    !                          ** default : 2.0
    !                          ** unit : m s-1
    !                          ** uri : https://github.com/SticsRPacks
        !- outputs:
    !            * name: potentialEvapotranspiration
    !                          ** description : Penman potential evapotranspiration; STICS etpp
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : rate
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
        potentialEvapotranspiration = penman_from_intermediates(netRadiation,  &
                latentHeat, slopeVapourPressure, psychrometricConstant,  &
                saturationDeficit, windSpeed)
    END SUBROUTINE model_penmanpotentialet

    FUNCTION penman_from_intermediates(net_radiation, &
        latent_heat, &
        slope, &
        psychrometric_constant, &
        saturation_deficit, &
        wind_speed) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: net_radiation
        REAL, INTENT(IN) :: latent_heat
        REAL, INTENT(IN) :: slope
        REAL, INTENT(IN) :: psychrometric_constant
        REAL, INTENT(IN) :: saturation_deficit
        REAL, INTENT(IN) :: wind_speed
        REAL:: res_cyml
        REAL:: WIND_FUNCTION_OFFSET
        REAL:: WIND_FUNCTION_SLOPE
        WIND_FUNCTION_OFFSET = 0.26
        WIND_FUNCTION_SLOPE = 0.54
        res_cyml = net_radiation / latent_heat * slope / (slope +  &
                psychrometric_constant) + (psychrometric_constant / (slope +  &
                psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 +  &
                (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit)
        res_cyml = MAX(res_cyml, 0.0)
    END FUNCTION penman_from_intermediates

END MODULE
