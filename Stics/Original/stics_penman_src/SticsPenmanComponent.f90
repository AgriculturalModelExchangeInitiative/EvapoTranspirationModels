MODULE Sticspenmanmod
    USE Psychrometricconstantmod
    USE Slopesaturationvapourpressuremod
    USE Saturationvapourpressuredeficitmod
    USE Latentheatofvaporizationmod
    USE Extraterrestrialradiationmod
    USE Insolationfractionmod
    USE Netradiationmod
    USE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Composition Begin%%
    SUBROUTINE model_sticspenman(atmosphericPressure, &
        meanTemperature, &
        vapourPressure, &
        prescribeLatentHeat, &
        latentHeatPrescribed, &
        latitude, &
        dayOfYear, &
        globalRadiation, &
        angstromA, &
        angstromB, &
        albedo, &
        windSpeed, &
        potentialEvapotranspiration, &
        netRadiation, &
        netLongwaveRadiation, &
        extraterrestrialRadiation, &
        insolationFraction, &
        saturationDeficit, &
        saturationVapourPressure, &
        slopeVapourPressure, &
        psychrometricConstant, &
        latentHeat)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: atmosphericPressure
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: vapourPressure
        LOGICAL, INTENT(IN) :: prescribeLatentHeat
        REAL, INTENT(IN) :: latentHeatPrescribed
        REAL, INTENT(IN) :: latitude
        INTEGER, INTENT(IN) :: dayOfYear
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: angstromA
        REAL, INTENT(IN) :: angstromB
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: slopeVapourPressure
        REAL, INTENT(OUT) :: saturationDeficit
        REAL, INTENT(OUT) :: saturationVapourPressure
        REAL, INTENT(OUT) :: latentHeat
        REAL, INTENT(OUT) :: extraterrestrialRadiation
        REAL:: solarDeclination
        REAL, INTENT(OUT) :: insolationFraction
        REAL, INTENT(OUT) :: netLongwaveRadiation
        REAL, INTENT(OUT) :: netRadiation
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPenman -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Penman potential evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 16-77 (the whole subroutine); call site initializations/iniclim.f90 l. 521, with tvent2m set at l. 324
    !            * ModelID: STICS.ET.Penman
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Penman (1948) as implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is a potential ET, not a reference-crop ET0: no plant height, LAI or canopy resistance enters it. Twelve inputs: dayOfYear, meanTemperature (degC), vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) daily; latitude (degree), atmosphericPressure (mbar), albedo, angstromA, angstromB, prescribeLatentHeat and latentHeatPrescribed (MJ kg-1) as parameters. The wind speed is used as given, at whatever height it was measured; STICS applies no height correction in this path. Eleven outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, latentHeat, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition.
    !            * ShortDescription: Computes the STICS Penman potential evapotranspiration from daily weather, for the AgMIP Wheat ET2 exercise.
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
    !            * name: prescribeLatentHeat
    !                          ** description : true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does
    !                          ** parametercategory : constant
    !                          ** datatype : BOOLEAN
    !                          ** default : false
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: latentHeatPrescribed
    !                          ** description : latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 2.45
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: latitude
    !                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 29.652
    !                          ** min : -90
    !                          ** max : 90
    !                          ** unit : degree
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: dayOfYear
    !                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    !                          ** variablecategory : exogenous
    !                          ** datatype : INT
    !                          ** default : 1
    !                          ** min : 1
    !                          ** max : 366
    !                          ** unit : d
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: globalRadiation
    !                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 10.0
    !                          ** min : 0
    !                          ** max : 50
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: angstromA
    !                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.18
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: angstromB
    !                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.62
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: albedo
    !                          ** description : surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.2
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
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
    !            * name: potentialEvapotranspiration
    !                          ** description : Penman potential evapotranspiration; STICS etpp
    !                          ** variablecategory : rate
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netRadiation
    !                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netLongwaveRadiation
    !                          ** description : net outgoing longwave radiation; STICS Rglo
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: extraterrestrialRadiation
    !                          ** description : daily extraterrestrial radiation; STICS rgex
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 60
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: insolationFraction
    !                          ** description : relative insolation fraction; STICS fracinsol
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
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
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant; STICS gamma
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; STICS L
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
        call  &
                model_psychrometricconstant(atmosphericPressure,psychrometricConstant)
        call  &
                model_slopesaturationvapourpressure(meanTemperature,slopeVapourPressure)
        call model_saturationvapourpressuredeficit(meanTemperature,  &
                vapourPressure,saturationDeficit,saturationVapourPressure)
        call model_latentheatofvaporization(meanTemperature,  &
                prescribeLatentHeat,  &
                latentHeatPrescribed,latentHeat)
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
    !%%CyML Composition End%%

END MODULE
