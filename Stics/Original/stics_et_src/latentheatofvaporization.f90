MODULE Latentheatofvaporizationmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_latentheatofvaporization(meanTemperature, &
        prescribeLatentHeat, &
        latentHeatPrescribed, &
        latentHeat)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: meanTemperature
        LOGICAL, INTENT(IN) :: prescribeLatentHeat
        REAL, INTENT(IN) :: latentHeatPrescribed
        REAL, INTENT(OUT) :: latentHeat
        REAL, PARAMETER :: LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0
        REAL, PARAMETER :: LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6
        REAL, PARAMETER :: JOULE_TO_MEGAJOULE = 1.0e-6
        !%%CyML Description Begin%%
        !- Name: LatentHeatOfVaporization -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Latent heat of vaporisation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    !            * Institution: INRAE
    !            * ExtendedDescription: Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1.
    !            * ShortDescription: Latent heat of vaporisation of water, which STICS makes a linear function of air temperature. Setting prescribeLatentHeat imposes a fixed value instead, which is the only way to vary lambda in this formulation.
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
        !- outputs:
    !            * name: latentHeat
    !                          ** description : latent heat of vaporisation; STICS L
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 2
    !                          ** max : 3
    !                          ** unit : MJ kg-1
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default: the latent heat is computed from air temperature, as calpenman.f90 does
    !                          ** param prescribeLatentHeat : false
    !                          ** param latentHeatPrescribed : 2.45
    !            * name: agmip_et2
    !                          ** description : AgMIP Wheat ET2 phase 1: lambda is a sensitivity factor, so it is imposed rather than computed
    !                          ** param prescribeLatentHeat : true
    !                          ** param latentHeatPrescribed : 2.45
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input meanTemperature : 15.0
    !                                        *** output latentHeat : 2.4655 (precision 4)
    !                          ** test : test2
    !                                        *** input meanTemperature : 30.0
    !                                        *** output latentHeat : 2.4301 (precision 4)
    !            * name: prescribed
    !                          ** parameterset : agmip_et2
    !                          ** description : the prescribed branch: latentHeat takes the imposed lambda and ignores meanTemperature
    !                          ** test : test1
    !                                        *** input meanTemperature : 15.0
    !                                        *** output latentHeat : 2.45 (precision 4)
    !                          ** test : test2
    !                                        *** input meanTemperature : 30.0
    !                                        *** output latentHeat : 2.45 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        IF(prescribeLatentHeat) THEN
            latentHeat = latentHeatPrescribed
        ELSE
            latentHeat = (LATENT_HEAT_AT_ZERO_CELSIUS -  &
                    (LATENT_HEAT_TEMPERATURE_SLOPE *  &
                    meanTemperature)) * JOULE_TO_MEGAJOULE
        END IF
        !%%CyML Compute End%%
    END SUBROUTINE model_latentheatofvaporization
    !%%CyML Model End%%

END MODULE
