MODULE Netradiationequilibriummod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_netradiationequilibrium(globalRadiation, &
        albedo, &
        latentHeat, &
        transmissionCoefficient, &
        netLongwaveConstant, &
        netRadiationEquivalentEvaporation)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(IN) :: latentHeat
        REAL, INTENT(IN) :: transmissionCoefficient
        REAL, INTENT(IN) :: netLongwaveConstant
        REAL, INTENT(OUT) :: netRadiationEquivalentEvaporation
        !%%CyML Description Begin%%
        !- Name: NetRadiationEquilibrium -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Net radiation for the equilibrium evaporation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 35 (rnet = (rg * (1 - alb) * 0.72 - 0.9504) / 2.5), with alb = 0.20 set at l. 29
    !            * Institution: INRAE
    !            * ExtendedDescription: Net radiation of the Priestley-Taylor path, in mm d-1 rather than MJ m-2 d-1: STICS divides by a hard-coded latent heat of 2.5 MJ kg-1 inside the expression itself, rnet = (Rg * (1 - albedo) * 0.72 - 0.9504) / 2.5, with the albedo set to 0.20 on the preceding line (utilities/climate/calceeq.f90 l. 29 and l. 35). The relationship is the regional one of Antonioletti and Brisson. Its net longwave term is the single constant 0.9504 MJ m-2 d-1: it does not depend on temperature, on humidity or on cloudiness, unlike the Brunt term that the STICS Penman path and most other AgMIP ET2 platforms use. That is the main structural difference to look at in the code comparison. The protocol NETRAD column is therefore not the same quantity: it is a Brunt-based net radiation in MJ m-2 d-1, so driving this path with it for the standardized-inputs step means dividing it by lambda and substituting one formulation for the other. That substitution is what the step is for, not an obstacle, but it is not a unit conversion of the same number. The shortwave transmission 0.72 and the longwave constant are exposed as inputs so the comparison can probe them, as is the albedo for the ALBEDO levels; the defaults reproduce STICS. The 2.5 MJ kg-1 is the latentHeat input itself, so the protocol lambda levels act here and nowhere else on this path: dividing the net radiation is the only route by which lambda reaches the Priestley-Taylor result.
    !            * ShortDescription: Net radiation expressed directly as a water depth, after Antonioletti and Brisson, as STICS computes it in calceeq.f90. The net longwave loss is a constant here, which is the main structural difference from the Penman path.
        !- inputs:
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
    !                          ** param albedo : 0.20
    !                          ** param latentHeat : 2.5
    !                          ** param transmissionCoefficient : 0.72
    !                          ** param netLongwaveConstant : 0.9504
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input globalRadiation : 10.0
    !                                        *** output netRadiationEquivalentEvaporation : 1.9238 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        netRadiationEquivalentEvaporation = (globalRadiation * (1.0 - albedo)  &
                * transmissionCoefficient - netLongwaveConstant) / latentHeat
        !%%CyML Compute End%%
    END SUBROUTINE model_netradiationequilibrium
    !%%CyML Model End%%

END MODULE
