MODULE Equilibriumevaporationmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_equilibriumevaporation(slopeVapourPressure, &
        psychrometricConstant, &
        netRadiationEquivalentEvaporation, &
        equilibriumEvaporation)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: slopeVapourPressure
        REAL, INTENT(IN) :: psychrometricConstant
        REAL, INTENT(IN) :: netRadiationEquivalentEvaporation
        REAL, INTENT(OUT) :: equilibriumEvaporation
        !%%CyML Description Begin%%
        !- Name: EquilibriumEvaporation -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Equilibrium evaporation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 38 (val = delt / (delt + gamma) * rnet)
    !            * Institution: INRAE
    !            * ExtendedDescription: Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.
    !            * ShortDescription: Equilibrium evaporation, the radiative part of the Penman partition, as the STICS function calceeq computes it.
        !- inputs:
    !            * name: slopeVapourPressure
    !                          ** description : slope of the saturation vapour pressure curve; STICS delt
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
    !            * name: netRadiationEquivalentEvaporation
    !                          ** description : net radiation as a water depth; STICS rnet
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 1.9238
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
        !- outputs:
    !            * name: equilibriumEvaporation
    !                          ** description : equilibrium evaporation; STICS eeq
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -10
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
    !                                        *** input slopeVapourPressure : 1.0975
    !                                        *** input psychrometricConstant : 0.65
    !                                        *** input netRadiationEquivalentEvaporation : 1.9238
    !                                        *** output equilibriumEvaporation : 1.2082 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        equilibriumEvaporation =  &
                equilibrium_from_intermediates(slopeVapourPressure,  &
                psychrometricConstant, netRadiationEquivalentEvaporation)
        !%%CyML Compute End%%
    END SUBROUTINE model_equilibriumevaporation
    !%%CyML Model End%%

    FUNCTION equilibrium_from_intermediates(slope, psychrometric_constant,  &
            net_radiation) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: slope
        REAL, INTENT(IN) :: psychrometric_constant
        REAL, INTENT(IN) :: net_radiation
        REAL:: res_cyml
        res_cyml = slope / (slope + psychrometric_constant) * net_radiation
        RETURN
    END FUNCTION equilibrium_from_intermediates

END MODULE
