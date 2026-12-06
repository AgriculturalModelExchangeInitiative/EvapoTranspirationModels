MODULE Sticspriestleytaylormod
    USE Psychrometricconstantmod
    USE Slopesaturationvapourpressuremod
    USE Netradiationequilibriummod
    USE Equilibriumevaporationmod
    USE Priestleytaylorreferenceetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Composition Begin%%
    SUBROUTINE model_sticspriestleytaylor(atmosphericPressure, &
        meanTemperature, &
        globalRadiation, &
        albedo, &
        latentHeat, &
        transmissionCoefficient, &
        netLongwaveConstant, &
        alphaPT, &
        referenceEvapotranspiration, &
        equilibriumEvaporation, &
        netRadiationEquivalentEvaporation, &
        slopeVapourPressure, &
        psychrometricConstant)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: atmosphericPressure
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: transmissionCoefficient
        REAL, INTENT(IN) :: netLongwaveConstant
        REAL, INTENT(IN) :: alphaPT
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: slopeVapourPressure
        REAL, INTENT(OUT) :: netRadiationEquivalentEvaporation
        REAL, INTENT(OUT) :: equilibriumEvaporation
        REAL, INTENT(OUT) :: referenceEvapotranspiration
        !- Name: SticsPriestleyTaylor -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Priestley-Taylor potential evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 11-41 (the whole function) and initializations/iniclim.f90 l. 468-483 (call site, alpha and clamp)
    !            * ModelID: STICS.ET.PriestleyTaylor
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Priestley and Taylor as implemented in STICS (station parameter P_codeetp = 4). AgMIP Wheat ET study 2 module code STPTXX. This is a potential ET, not a reference-crop ET0: no plant height, LAI or canopy resistance enters it. Inputs: meanTemperature (degC) and globalRadiation (MJ m-2 d-1) daily; atmosphericPressure (mbar), alphaPT, albedo, latentHeat (MJ kg-1), transmissionCoefficient and netLongwaveConstant (MJ m-2 d-1) as parameters. Five outputs, returned in call-chain order, with referenceEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, referenceEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition.
    !            * ShortDescription: Computes the STICS Priestley-Taylor potential evapotranspiration from daily weather, for the AgMIP Wheat ET2 exercise.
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
    !            * name: albedo
    !                          ** description : surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.20
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 2.5
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: transmissionCoefficient
    !                          ** description : shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.72
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: netLongwaveConstant
    !                          ** description : constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.9504
    !                          ** min : 0
    !                          ** max : 10
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: alphaPT
    !                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 1.26
    !                          ** min : 0
    !                          ** max : 3
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
        !- outputs:
    !            * name: referenceEvapotranspiration
    !                          ** description : Priestley-Taylor reference evapotranspiration; STICS tetp
    !                          ** variablecategory : rate
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: equilibriumEvaporation
    !                          ** description : equilibrium evaporation; STICS eeq
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netRadiationEquivalentEvaporation
    !                          ** description : net radiation expressed as a water depth; STICS rnet in calceeq.f90
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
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
        call  &
                model_psychrometricconstant(atmosphericPressure,psychrometricConstant)
        call  &
                model_slopesaturationvapourpressure(meanTemperature,slopeVapourPressure)
        call model_netradiationequilibrium(globalRadiation, albedo,  &
                latentHeat, transmissionCoefficient,  &
                netLongwaveConstant,netRadiationEquivalentEvaporation)
        call model_equilibriumevaporation(slopeVapourPressure,  &
                psychrometricConstant,  &
                netRadiationEquivalentEvaporation,equilibriumEvaporation)
        call model_priestleytaylorreferenceet(equilibriumEvaporation,  &
                alphaPT,referenceEvapotranspiration)
    END SUBROUTINE model_sticspriestleytaylor
    !%%CyML Composition End%%

END MODULE
