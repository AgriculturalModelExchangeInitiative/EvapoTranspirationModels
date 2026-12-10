MODULE Netradiationequivalentevaporationmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_netradiationequivalentevaporation(netRadiation, &
        latentHeat, &
        netRadiationEquivalentEvaporation)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: netRadiation
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(OUT) :: netRadiationEquivalentEvaporation
        !%%CyML Description Begin%%
        !- Name: NetRadiationEquivalentEvaporation -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Net radiation as equivalent evaporation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Allen R.G. et al. (1998) FAO Irrigation and Drainage Paper 56, eqn 20; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), path relative to stics/src/: utilities/climate/calceeq.f90 l. 35, where the division by 2.5 is embedded in the net radiation expression
    !            * Institution: INRAE
    !            * ExtendedDescription: One division, net radiation over the latent heat of vaporisation, turning an energy flux in MJ m-2 d-1 into the depth of water that flux would evaporate, in mm d-1. FAO-56 calls the result the equivalent evaporation and writes the division as the factor 0.408, which is 1 / 2.45; STICS embeds it in calceeq (utilities/climate/calceeq.f90 l. 35) with the constant 2.5, so 0.400, a 2 percent difference. This unit exists so that a composition can be driven by the AgMIP Wheat ET study 2 NETRAD column, which is given in MJ m-2 d-1, while the STICS Priestley-Taylor chain downstream consumes a water depth. Without it the division falls to the caller, where forgetting it does not fail but returns a potential evapotranspiration about 2.5 times too large. It is also the only place where the protocol LAMBDA level acts on that chain, the 2.5 MJ kg-1 of calceeq being replaced by the supplied value. Note that this is a unit conversion of one and the same quantity, not a change of formulation: it does not make a Brunt-based net radiation comparable with the Antonioletti and Brisson one that NetRadiationEquilibrium computes, which is a different number for a different reason.
    !            * ShortDescription: Divides a net radiation by the latent heat of vaporisation, giving the equivalent evaporation in mm d-1.
        !- inputs:
    !            * name: netRadiation
    !                          ** description : net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** default : 4.8096
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 2.5
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
        !- outputs:
    !            * name: netRadiationEquivalentEvaporation
    !                          ** description : net radiation expressed as a water depth; STICS rnet in calceeq.f90
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param latentHeat : 2.5
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : the net radiation the NetRadiationEquilibrium unit produces before its own division, so that the two paths meet on the same number
    !                          ** test : test1
    !                                        *** input netRadiation : 4.8096
    !                                        *** output netRadiationEquivalentEvaporation : 1.9238 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        netRadiationEquivalentEvaporation = netRadiation / latentHeat
        !%%CyML Compute End%%
    END SUBROUTINE model_netradiationequivalentevaporation
    !%%CyML Model End%%

END MODULE
