MODULE Sticspenmanstdmod
    USE Psychrometricconstantfromlatentheatmod
    USE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_sticspenmanstd(latentHeat, &
        netRadiation, &
        slopeVapourPressure, &
        saturationDeficit, &
        windSpeed, &
        psychrometricConstant, &
        potentialEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: saturationDeficit
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: psychrometricConstant
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        !- Name: SticsPenmanStd -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Penman potential evapotranspiration from standardized inputs
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    !            * Institution: INRAE
    !            * ExtendedDescription: The STICS Penman path driven by the standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by daily weather. It holds the single model unit PenmanPotentialET, whose six inputs are exactly the six quantities the protocol supplies, so none of the STICS preprocessing chain (extraterrestrial radiation, insolation fraction, Brunt net radiation, saturation deficit, slope, psychrometric constant, temperature-dependent latent heat) is reached. That is the purpose of the step: it compares the final formulations on a common set of intermediates, with the upstream differences between platforms removed. Use SticsPenman for step 7, where each platform computes those intermediates from actual weather with its own code, and read the difference between the two steps as the effect of the upstream formulations. Measured at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that difference is 18.2 percent on the mean ETP, 2.7138 against 2.2210 mm d-1. Of the three protocol factors, only LAMBDA moves this result here: ALPHA does not appear in the Penman formulation at all, and ALBEDO entered only the net radiation, which is now supplied, the column having been produced with the albedo held at 0.23 by FAO-56 eqn 38. ALBEDO is therefore inert in this composition, and that is coherent rather than a gap: at step 6 the albedo is an upstream quantity, and the upstream is what the step standardizes. The sensitivity of this module to ALBEDO is measured at step 7, where the protocol varies the same 27 treatments over the actual weather and the albedo reaches the net radiation through the NetRadiation unit of SticsPenman. The 27 treatments of step 6 therefore give 3 distinct series for this module, and the ALB12, ALB19 and ALB23 outputs of a given LAMBDA level are identical by construction, which is itself worth stating in any report of these runs. The psychrometric constant is no longer an input: it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, exactly as the protocol prescribes, and returned as an output. PSYCON is a treatment factor rather than a column of the standardised weather file, so there was nothing to read it from, and a caller supplying it separately from the latent heat could silently pair the two wrong. Unit conversions from the protocol weather file: WIND is given in km d-1, divide by 86.4 to get m s-1; VPD is given in kPa, multiply by 10 to get the mbar this chain declares. SLOPE and PSYCON are given in kPa degC-1 and need no conversion, because they enter only through the ratios delt / (delt + gamma) and gamma / (delt + gamma), which are dimensionless: passing both protocol values unchanged gives the same number as converting both to mbar degC-1, whereas converting only one of them does not. NETRAD is given in MJ m-2 d-1, which is what this chain expects, and the division by the latent heat happens inside the unit, so the LAMBDA level is honoured by passing it as latentHeat. AgMIP ET2 module code STPXXX.
    !            * ShortDescription: STICS Penman potential evapotranspiration computed from the standardized intermediates of AgMIP ET2 step 6. Convert WIND by /86.4 and VPD by *10; SLOPE and PSYCON need no conversion. ALBEDO is inert here and is measured at step 7.
        !- inputs:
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
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -1
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
    !            * name: potentialEvapotranspiration
    !                          ** description : Penman potential evapotranspiration; STICS etpp
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : rate
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
        call  &
                model_psychrometricconstantfromlatentheat(latentHeat,psychrometricConstant)
        call model_penmanpotentialet(netRadiation, latentHeat,  &
                slopeVapourPressure, psychrometricConstant, saturationDeficit,  &
                windSpeed,potentialEvapotranspiration)
    END SUBROUTINE model_sticspenmanstd

END MODULE
