MODULE Sticspenmanmod
    USE Slopesaturationvapourpressuremod
    USE Saturationvapourpressuredeficitmod
    USE Psychrometricconstantfromlatentheatmod
    USE Extraterrestrialradiationmod
    USE Insolationfractionmod
    USE Netradiationmod
    USE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_sticspenman(meanTemperature, &
        vapourPressure, &
        latentHeat, &
        latitude, &
        dayOfYear, &
        globalRadiation, &
        angstromA, &
        angstromB, &
        albedo, &
        windSpeed, &
        slopeVapourPressure, &
        saturationDeficit, &
        saturationVapourPressure, &
        psychrometricConstant, &
        extraterrestrialRadiation, &
        solarDeclination, &
        insolationFraction, &
        netLongwaveRadiation, &
        netRadiation, &
        potentialEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: vapourPressure
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: latitude
        INTEGER, INTENT(IN) :: dayOfYear
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: angstromA
        REAL, INTENT(IN) :: angstromB
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: slopeVapourPressure
        REAL, INTENT(OUT) :: saturationDeficit
        REAL, INTENT(OUT) :: saturationVapourPressure
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: extraterrestrialRadiation
        REAL, INTENT(OUT) :: solarDeclination
        REAL, INTENT(OUT) :: insolationFraction
        REAL, INTENT(OUT) :: netLongwaveRadiation
        REAL, INTENT(OUT) :: netRadiation
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPenman -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Penman potential evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 16-77 (the whole subroutine); call site initializations/iniclim.f90 l. 521, with tvent2m set at l. 324
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Penman (1948) as implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is what the STICS book calls a reference potential evapotranspiration: a potential ET for a reference canopy, that canopy being standard well-watered grass, with the surface fixed inside the equations through a hard-coded albedo and coefficients calibrated for it. The crop is introduced afterwards by the crop-coefficient approach of Brisson (1992): ketp.f90 l. 73-78 computes eo = tetp * P_kmax, P_kmax being the maximum crop coefficient relative to that reference. It is the FAO Kc approach with Penman (1948) as the reference, not the FAO-56 Penman-Monteith grass ET0, which specifies another surface (albedo 0.23, height 0.12 m, surface resistance 70 s m-1) that this formulation does not reach, having no surface resistance. Plant height, LAI and canopy resistance are therefore not inputs, which is why the AgMIP ET2 factors PHTD and LAID cannot act on this module. Ten inputs: dayOfYear, meanTemperature (degC), vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) daily; latitude (degree), albedo, angstromA, angstromB and latentHeat (MJ kg-1) as parameters. The latent heat and the psychrometric constant are both fixed by the protocol rather than computed, so this composition is STICS Penman as AgMIP ET2 parameterises it and not STICS Penman as a STICS run would execute it. latentHeat is an input, one of the three lambda levels, and PsychrometricConstantFromLatentHeat turns it into the gamma the protocol pairs with that level. Two STICS steps are therefore absent: LatentHeatOfVaporization, which derives the latent heat from air temperature and so would make it vary daily, and PsychrometricConstant, which derives gamma from the station pressure with a 0.65 that already lumps in a fixed latent heat and so cannot follow a varying lambda. Both units remain in the package and are called by SticsPenmanOriginal, which is this same chain as a STICS run executes it. The atmospheric pressure is not an input for the same reason: nothing downstream would use it. The wind speed is used as given, at whatever height it was measured; STICS applies no height correction in this path. Ten outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition.
    !            * ShortDescription: Computes the STICS Penman potential evapotranspiration from daily weather, for the AgMIP Wheat ET2 exercise.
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
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 2.0
    !                          ** max : 3.0
    !                          ** default : 2.45
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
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
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -1
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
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
                model_slopesaturationvapourpressure(meanTemperature,slopeVapourPressure)
        call model_saturationvapourpressuredeficit(meanTemperature,  &
                vapourPressure,saturationDeficit,saturationVapourPressure)
        call  &
                model_psychrometricconstantfromlatentheat(latentHeat,psychrometricConstant)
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
    END SUBROUTINE model_sticspenman

END MODULE
