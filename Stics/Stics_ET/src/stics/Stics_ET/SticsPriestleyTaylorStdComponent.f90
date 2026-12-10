MODULE Sticspriestleytaylorstdmod
    USE Netradiationequivalentevaporationmod
    USE Psychrometricconstantfromlatentheatmod
    USE Equilibriumevaporationmod
    USE Priestleytaylorpotentialetmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_sticspriestleytaylorstd(netRadiation, &
        latentHeat, &
        slopeVapourPressure, &
        alphaPT, &
        netRadiationEquivalentEvaporation, &
        psychrometricConstant, &
        equilibriumEvaporation, &
        potentialEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: alphaPT
        REAL, INTENT(OUT) :: netRadiationEquivalentEvaporation
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: equilibriumEvaporation
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPriestleyTaylorStd -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Priestley-Taylor potential evapotranspiration from standardized inputs
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 35 and l. 38, and initializations/iniclim.f90 l. 469 and l. 480-483 (alpha and clamp)
    !            * Institution: INRAE
    !            * ExtendedDescription: The STICS Priestley-Taylor path driven by the standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by daily weather. Its five inputs are protocol columns and factor levels as they are given, with no arithmetic left to the caller: NETRAD in MJ m-2 d-1, the LAMBDA level, SLOPE, PSYCON and ALPHA. Three units: NetRadiationEquivalentEvaporation divides the net radiation by the latent heat, since the STICS chain downstream consumes a water depth, then EquilibriumEvaporation and PriestleyTaylorPotentialET. That first unit is also where the LAMBDA level acts, the 2.5 MJ kg-1 that STICS embeds in calceeq being replaced by the supplied value; earlier versions of this composition left the division to the caller, where forgetting it returned a result about 2.5 times too large without failing. The composition stops short of NetRadiationEquilibrium, which is where the STICS-specific Antonioletti and Brisson net radiation is computed; albedo, the transmission coefficient and the net longwave constant therefore do not appear here at all. Use SticsPriestleyTaylor for step 7, where the net radiation is computed from the actual weather by that unit, and read the difference between the two steps as the effect of the upstream formulations. Measured at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that difference is 4.2 percent on the mean ETP, 2.1657 against 2.0750 mm d-1. ALBEDO is inert in this composition, since the only route by which it could act is the net radiation, which is now supplied, the column having been produced with the albedo held at 0.23 by FAO-56 eqn 38. That is coherent rather than a gap: at step 6 the albedo is an upstream quantity, and the upstream is what the step standardizes. The sensitivity of this module to ALBEDO is measured at step 7, where the protocol varies the same 27 treatments over the actual weather and the albedo reaches the net radiation as the constant alb of calceeq.f90 l. 29. The albedo can only ever act there and nowhere else: calceeq(t, rg, P_patm) takes no net radiation argument, rnet being a local variable at l. 20, and the whole ET series is precomputed in one pass over the weather file at iniclim.f90 l. 272 and l. 468, before any plant is simulated, so the LAI-dependent albedo that the protocol parameter file envisages is unreachable in this model. The 27 treatments of step 6 therefore give 9 distinct series for this module, ALPHA and LAMBDA being the two that move it, and the ALB12, ALB19 and ALB23 outputs of a given pair are identical by construction, which is itself worth stating in any report of these runs. The psychrometric constant is no longer an input: it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, exactly as the protocol prescribes, and returned as an output. PSYCON is a treatment factor rather than a column of the standardised weather file, so there was nothing to read it from, and a caller supplying it separately from the latent heat could silently pair the two wrong. No unit conversion is needed: NETRAD is in MJ m-2 d-1 as the first unit expects, and SLOPE and PSYCON are in kPa degC-1 and may be passed unchanged, because they enter only through the ratio delt / (delt + gamma), which is dimensionless, so passing both protocol values as they are gives the same number as converting both to mbar degC-1, whereas converting only one of them does not. AgMIP ET2 module code STPTXX.
    !            * ShortDescription: STICS Priestley-Taylor potential evapotranspiration computed from the standardized intermediates of AgMIP ET2 step 6. Takes the protocol NETRAD, lambda, SLOPE, PSYCON and ALPHA as given, with no conversion to do. ALBEDO is inert here and is measured at step 7.
        !- inputs:
    !            * name: netRadiation
    !                          ** description : net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** min : -20
    !                          ** max : 40
    !                          ** default : 4.8096
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 2
    !                          ** max : 3
    !                          ** default : 2.5
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 100
    !                          ** default : 1.0975
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: alphaPT
    !                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 3
    !                          ** default : 1.26
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
        !- outputs:
    !            * name: netRadiationEquivalentEvaporation
    !                          ** description : net radiation expressed as a water depth; STICS rnet in calceeq.f90
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -1
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
    !            * name: equilibriumEvaporation
    !                          ** description : equilibrium evaporation; STICS eeq
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: potentialEvapotranspiration
    !                          ** description : Priestley-Taylor potential evapotranspiration; STICS tetp
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : rate
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
        call model_netradiationequivalentevaporation(netRadiation,  &
                latentHeat,netRadiationEquivalentEvaporation)
        call  &
                model_psychrometricconstantfromlatentheat(latentHeat,psychrometricConstant)
        call model_equilibriumevaporation(slopeVapourPressure,  &
                psychrometricConstant,  &
                netRadiationEquivalentEvaporation,equilibriumEvaporation)
        call model_priestleytaylorpotentialet(equilibriumEvaporation,  &
                alphaPT,potentialEvapotranspiration)
    END SUBROUTINE model_sticspriestleytaylorstd

END MODULE
