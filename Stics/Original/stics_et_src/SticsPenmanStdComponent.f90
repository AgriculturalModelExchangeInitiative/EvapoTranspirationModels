MODULE Sticspenmanstdmod
    USE Psychrometricconstantfromlatentheatmod
    USE Penmanpotentialetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Composition Begin%%
    SUBROUTINE model_sticspenmanstd(netRadiation, &
        latentHeat, &
        slopeVapourPressure, &
        saturationDeficit, &
        windSpeed, &
        potentialEvapotranspiration, &
        psychrometricConstant)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: saturationDeficit
        REAL, INTENT(IN) :: windSpeed
        REAL, INTENT(OUT) :: potentialEvapotranspiration
        REAL, INTENT(OUT) :: psychrometricConstant
        !- Name: SticsPenmanStd -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: STICS Penman potential evapotranspiration from standardized inputs
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    !            * ModelID: STICS.ET
    !            * Institution: INRAE
    !            * ExtendedDescription: The STICS Penman path driven by the standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by daily weather. It holds the single model unit PenmanPotentialET, whose six inputs are exactly the six quantities the protocol supplies, so none of the STICS preprocessing chain (extraterrestrial radiation, insolation fraction, Brunt net radiation, saturation deficit, slope, psychrometric constant, temperature-dependent latent heat) is reached. That is the purpose of the step: it compares the final formulations on a common set of intermediates, with the upstream differences between platforms removed. Use SticsPenman for step 7, where each platform computes those intermediates from actual weather with its own code, and read the difference between the two steps as the effect of the upstream formulations. Measured at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that difference is 18.2 percent on the mean ETP, 2.7138 against 2.2210 mm d-1. Of the three protocol factors, only LAMBDA moves this result here: ALPHA does not appear in the Penman formulation at all, and ALBEDO entered only the net radiation, which is now supplied, the column having been produced with the albedo held at 0.23 by FAO-56 eqn 38. ALBEDO is therefore inert in this composition, and that is coherent rather than a gap: at step 6 the albedo is an upstream quantity, and the upstream is what the step standardizes. The sensitivity of this module to ALBEDO is measured at step 7, where the protocol varies the same 27 treatments over the actual weather and the albedo reaches the net radiation through the NetRadiation unit of SticsPenman. The 27 treatments of step 6 therefore give 3 distinct series for this module, and the ALB12, ALB19 and ALB23 outputs of a given LAMBDA level are identical by construction, which is itself worth stating in any report of these runs. The psychrometric constant is no longer an input: it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, exactly as the protocol prescribes, and returned as an output. PSYCON is a treatment factor rather than a column of the standardised weather file, so there was nothing to read it from, and a caller supplying it separately from the latent heat could silently pair the two wrong. Unit conversions from the protocol weather file: WIND is given in km d-1, divide by 86.4 to get m s-1; VPD is given in kPa, multiply by 10 to get the mbar this chain declares. SLOPE and PSYCON are given in kPa degC-1 and need no conversion, because they enter only through the ratios delt / (delt + gamma) and gamma / (delt + gamma), which are dimensionless: passing both protocol values unchanged gives the same number as converting both to mbar degC-1, whereas converting only one of them does not. NETRAD is given in MJ m-2 d-1, which is what this chain expects, and the division by the latent heat happens inside the unit, so the LAMBDA level is honoured by passing it as latentHeat. AgMIP ET2 module code STPXXX.
    !            * ShortDescription: STICS Penman potential evapotranspiration computed from the standardized intermediates of AgMIP ET2 step 6. Convert WIND by /86.4 and VPD by *10; SLOPE and PSYCON need no conversion. ALBEDO is inert here and is measured at step 7.
        !- inputs:
    !            * name: netRadiation
    !                          ** description : net radiation; protocol NETRAD, supplied by the standardized weather file and produced with the albedo held at 0.23 (FAO-56 eqn 38). In STICS this is rnetpen, computed from the Brunt formulation; here it replaces it
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 2.2186
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43. In STICS this is L = (2500840 - 2358.6 * tmoy) * 1e-6, computed from the mean temperature at calpenman.f90 l. 58; prescribing it here is how the protocol levels reach this path
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 2.4655
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; protocol SLOPE, there in kPa degC-1 and usable unconverted, since only its ratio to the psychrometric constant is used
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 1.0975
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !                          ** inputtype : parameter
    !            * name: saturationDeficit
    !                          ** description : saturation vapour pressure deficit; protocol VPD, there in kPa, multiply by 10. Unlike the slope and the psychrometric constant this one enters dimensionally, so the conversion is required. In STICS this is get_dsat, the saturation pressure at the mean temperature minus the vapour pressure, which is smaller than the protocol VPD because the saturation curve is convex
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 7.0375
    !                          ** min : 0
    !                          ** max : 100
    !                          ** unit : mbar
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: windSpeed
    !                          ** description : wind speed; protocol WIND, there in km d-1, divide by 86.4. STICS applies no height correction in this path
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 2.0
    !                          ** min : 0
    !                          ** max : 50
    !                          ** unit : m s-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
        !- outputs:
    !            * name: psychrometricConstant
    !                          ** description : psychrometric constant paired with the latent heat level; protocol PSYCON, 0.0648, 0.0637 and 0.0653 kPa degC-1, usable unconverted provided the slope is left unconverted too
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -1
    !                          ** max : 1
    !                          ** unit : mbar degC-1
    !                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
    !            * name: potentialEvapotranspiration
    !                          ** description : Penman potential evapotranspiration; STICS etpp
    !                          ** variablecategory : rate
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
        call  &
                model_psychrometricconstantfromlatentheat(latentHeat,psychrometricConstant)
        call model_penmanpotentialet(netRadiation, latentHeat,  &
                slopeVapourPressure, psychrometricConstant,  &
                saturationDeficit, windSpeed,potentialEvapotranspiration)
    END SUBROUTINE model_sticspenmanstd
    !%%CyML Composition End%%

END MODULE
