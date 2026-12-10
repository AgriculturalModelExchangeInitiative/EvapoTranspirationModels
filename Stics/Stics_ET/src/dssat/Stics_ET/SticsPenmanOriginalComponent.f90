MODULE Sticspenmanoriginalmod
    USE Psychrometricconstantmod
    USE Latentheatofvaporizationmod
    USE Slopesaturationvapourpressuremod
    USE Saturationvapourpressuredeficitmod
    USE Extraterrestrialradiationmod
    USE Insolationfractionmod
    USE Netradiationmod
    USE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_sticspenmanoriginal(atmosphericPressure, &
        meanTemperature, &
        prescribeLatentHeat, &
        latentHeatPrescribed, &
        vapourPressure, &
        latitude, &
        dayOfYear, &
        globalRadiation, &
        angstromA, &
        angstromB, &
        albedo, &
        windSpeed, &
        psychrometricConstant, &
        latentHeat, &
        slopeVapourPressure, &
        saturationDeficit, &
        saturationVapourPressure, &
        extraterrestrialRadiation, &
        solarDeclination, &
        insolationFraction, &
        netLongwaveRadiation, &
        netRadiation, &
        potentialEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: atmosphericPressure
        REAL, INTENT(IN) :: meanTemperature
        LOGICAL, INTENT(IN) :: prescribeLatentHeat
        REAL, INTENT(IN) :: latentHeatPrescribed
        REAL, INTENT(IN) :: vapourPressure
        REAL, INTENT(IN) :: latitude
        INTEGER, INTENT(IN) :: dayOfYear
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: angstromA
        REAL, INTENT(IN) :: angstromB
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: latentHeat
        REAL, INTENT(OUT) :: slopeVapourPressure
        REAL, INTENT(OUT) :: saturationDeficit
        REAL, INTENT(OUT) :: saturationVapourPressure
        REAL, INTENT(OUT) :: extraterrestrialRadiation
        REAL, INTENT(OUT) :: solarDeclination
        REAL, INTENT(OUT) :: insolationFraction
        REAL, INTENT(OUT) :: netLongwaveRadiation
        REAL, INTENT(OUT) :: netRadiation
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPenmanOriginal -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Penman potential evapotranspiration, as a STICS run executes it
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 16-77 (the whole subroutine); call site initializations/iniclim.f90 l. 521, with tvent2m set at l. 324
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Penman (1948) exactly as STICS computes it (station parameter P_codeetp = 2), with Brunt-type net longwave radiation. This composition is the counterpart of SticsPenman: same units, same formulas, but the two quantities the AgMIP Wheat ET2 protocol prescribes are computed here instead of being imposed. PsychrometricConstant derives gamma from the station pressure as calpenman.f90 l. 52 does, gamma = 0.65 * P_patm / 1000, and LatentHeatOfVaporization derives the latent heat from air temperature as l. 58 does, L = (2500840 - 2358.6 * tmoy) * 1e-6, so both vary with the weather rather than being treatment levels. Use SticsPenman for the AgMIP ET2 exercise and this composition to reproduce a STICS simulation. Leave prescribeLatentHeat false: setting it true short-circuits the temperature dependence and makes this composition equivalent to SticsPenman except for gamma. angstromA, angstromB and albedo are hard-coded in calpenman.f90 as 0.18, 0.62 and 0.2; they are inputs here, with those values as defaults, because the units are shared with SticsPenman. The wind speed is used as given, at whatever height it was measured; STICS applies no height correction in this path. Ten outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, latentHeat, slopeVapourPressure, saturationDeficit, saturationVapourPressure, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition.
    !            * ShortDescription: Computes the STICS Penman potential evapotranspiration from daily weather, with the latent heat and the psychrometric constant computed as STICS computes them.
        !- inputs:
    !            * name: atmosphericPressure
    !                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 500
    !                          ** max : 1100
    !                          ** default : 1000.0
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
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
    !            * name: prescribeLatentHeat
    !                          ** description : true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : BOOLEAN
    !                          ** default : false
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: latentHeatPrescribed
    !                          ** description : latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 2
    !                          ** max : 3
    !                          ** default : 2.45
    !                          ** unit : MJ kg-1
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
    !            * name: latitude
    !                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : -90
    !                          ** max : 90
    !                          ** default : 29.652
    !                          ** unit : degree
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: dayOfYear
    !                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : INT
    !                          ** min : 1
    !                          ** max : 366
    !                          ** default : 1
    !                          ** unit : d
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: globalRadiation
    !                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 50
    !                          ** default : 10.0
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: angstromA
    !                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** default : 0.18
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: angstromB
    !                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** default : 0.62
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: albedo
    !                          ** description : surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** default : 0.2
    !                          ** unit : 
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
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant; STICS gamma
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; STICS L
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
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
    !            * name: extraterrestrialRadiation
    !                          ** description : daily extraterrestrial radiation; STICS rgex
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 60
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: solarDeclination
    !                          ** description : solar declination
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -0.5
    !                          ** max : 0.5
    !                          ** unit : rad
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: insolationFraction
    !                          ** description : relative insolation fraction; STICS fracinsol
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netLongwaveRadiation
    !                          ** description : net outgoing longwave radiation; STICS Rglo
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netRadiation
    !                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: potentialEvapotranspiration
    !                          ** description : Penman potential evapotranspiration; STICS etpp
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : rate
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
        call  &
                model_psychrometricconstant(atmosphericPressure,psychrometricConstant)
        call model_latentheatofvaporization(meanTemperature,  &
                prescribeLatentHeat, latentHeatPrescribed,latentHeat)
        call  &
                model_slopesaturationvapourpressure(meanTemperature,slopeVapourPressure)
        call model_saturationvapourpressuredeficit(meanTemperature,  &
                vapourPressure,saturationDeficit,saturationVapourPressure)
        call model_extraterrestrialradiation(latitude,  &
                dayOfYear,extraterrestrialRadiation,solarDeclination)
        call model_insolationfraction(globalRadiation,  &
                extraterrestrialRadiation, angstromA, angstromB,insolationFraction)
        call model_netradiation(globalRadiation, meanTemperature,  &
                vapourPressure, insolationFraction,  &
                albedo,netLongwaveRadiation,netRadiation)
        call model_penmanpotentialet(netRadiation, latentHeat,  &
                slopeVapourPressure, psychrometricConstant, saturationDeficit,  &
                windSpeed,potentialEvapotranspiration)
    END SUBROUTINE model_sticspenmanoriginal

END MODULE
