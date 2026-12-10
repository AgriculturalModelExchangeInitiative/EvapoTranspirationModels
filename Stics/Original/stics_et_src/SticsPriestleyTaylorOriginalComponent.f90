MODULE Sticspriestleytaylororiginalmod
    USE Psychrometricconstantmod
    USE Slopesaturationvapourpressuremod
    USE Netradiationequilibriummod
    USE Equilibriumevaporationmod
    USE Priestleytaylorpotentialetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Composition Begin%%
    SUBROUTINE model_sticspriestleytaylororiginal(meanTemperature, &
        globalRadiation, &
        atmosphericPressure, &
        albedo, &
        latentHeat, &
        transmissionCoefficient, &
        netLongwaveConstant, &
        alphaPT, &
        potentialEvapotranspiration, &
        equilibriumEvaporation, &
        netRadiationEquivalentEvaporation, &
        slopeVapourPressure, &
        psychrometricConstant)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: atmosphericPressure
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: transmissionCoefficient
        REAL, INTENT(IN) :: netLongwaveConstant
        REAL, INTENT(IN) :: alphaPT
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: slopeVapourPressure
        REAL, INTENT(OUT) :: netRadiationEquivalentEvaporation
        REAL, INTENT(OUT) :: equilibriumEvaporation
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPriestleyTaylorOriginal -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Priestley-Taylor potential evapotranspiration, as a STICS run executes it
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 11-41 (the whole function) and initializations/iniclim.f90 l. 468-483 (call site, alpha and clamp)
    !            * ModelID: STICS.ET
    !            * Institution: INRAE
    !            * ExtendedDescription: Potential evapotranspiration after Priestley and Taylor exactly as STICS computes it (station parameter P_codeetp = 4). This composition is the counterpart of SticsPriestleyTaylor: same units, same formulas, but the psychrometric constant is computed rather than imposed. PsychrometricConstant derives gamma from the station pressure as calceeq.f90 l. 26 does, gamma = 0.65 * P_patm / 1000, instead of being paired with a prescribed lambda as the AgMIP Wheat ET2 protocol requires. Use SticsPriestleyTaylor for the AgMIP ET2 exercise and this composition to reproduce a STICS simulation. The latent heat is NOT computed here, and LatentHeatOfVaporization is not called: calceeq.f90 l. 35 fixes it at 2.5 MJ kg-1 inside the net radiation, so latentHeat stays an input with 2.5 as its default. albedo is hard-coded to 0.20 at l. 29, under a comment reading P_albedo although no parameter is read; transmissionCoefficient 0.72 and netLongwaveConstant 0.9504 come from the Antonioletti and Brisson relationship at l. 35 and are not STICS parameters either. All four are inputs here, with the STICS values as defaults, because the units are shared with SticsPriestleyTaylor. Note that calceeq.f90 computes the net radiation as a water depth in mm while its comment gives MJ m-2, and that its local delt, labelled a saturation deficit, is in fact the slope of the saturation vapour pressure curve. Five outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition.
    !            * ShortDescription: Computes the STICS Priestley-Taylor potential evapotranspiration from daily weather, with the psychrometric constant derived from the station pressure as STICS derives it.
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
    !            * name: atmosphericPressure
    !                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm, 1000 in the standard station
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 1000.0
    !                          ** min : 500
    !                          ** max : 1100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: albedo
    !                          ** description : surface albedo; hard-coded to 0.20 in STICS calceeq.f90
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 0.20
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, which never derives it from air temperature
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
    !                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 1.26
    !                          ** min : 0
    !                          ** max : 3
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
        !- outputs:
    !            * name: potentialEvapotranspiration
    !                          ** description : Priestley-Taylor potential evapotranspiration; STICS tetp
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
    !                          ** description : psychrometric constant derived from the station pressure; STICS gamma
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
        call model_priestleytaylorpotentialet(equilibriumEvaporation,  &
                alphaPT,potentialEvapotranspiration)
    END SUBROUTINE model_sticspriestleytaylororiginal
    !%%CyML Composition End%%

END MODULE
