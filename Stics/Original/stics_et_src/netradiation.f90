MODULE Netradiationmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_netradiation(globalRadiation, &
        meanTemperature, &
        vapourPressure, &
        insolationFraction, &
        albedo, &
        netLongwaveRadiation, &
        netRadiation)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: globalRadiation
        REAL, INTENT(IN) :: meanTemperature
        REAL, INTENT(IN) :: vapourPressure
        REAL, INTENT(IN) :: insolationFraction
        REAL, INTENT(IN) :: albedo
        REAL, INTENT(OUT) :: netLongwaveRadiation
        REAL, INTENT(OUT) :: netRadiation
        REAL, PARAMETER :: STEFAN_BOLTZMANN_DAILY = 4.9e-9
        REAL, PARAMETER :: ZERO_CELSIUS_IN_KELVIN = 273.16
        REAL, PARAMETER :: CLOUDINESS_OFFSET = 0.1
        REAL, PARAMETER :: CLOUDINESS_SLOPE = 0.9
        REAL, PARAMETER :: BRUNT_A = 0.56
        REAL, PARAMETER :: BRUNT_B = 0.08
        !%%CyML Description Begin%%
        !- Name: NetRadiation -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Net radiation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 63 (Brunt net longwave Rglo) and l. 64 (rnetpen = (1 - 0.2) * trg - Rglo)
    !            * Institution: INRAE
    !            * ExtendedDescription: Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.
    !            * ShortDescription: Net radiation as the shortwave balance minus a Brunt-type net longwave loss, which STICS names Rglo. Reported as NETRAD in the AgMIP ET2 protocol, in the same unit.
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
    !            * name: insolationFraction
    !                          ** description : relative insolation fraction; STICS fracinsol
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 0.5082
    !                          ** min : 0
    !                          ** max : 1
    !                          ** unit : 
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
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
        !- outputs:
    !            * name: netLongwaveRadiation
    !                          ** description : net outgoing longwave radiation; STICS Rglo
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 30
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: netRadiation
    !                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -20
    !                          ** max : 40
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param albedo : 0.2
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input globalRadiation : 10.0
    !                                        *** input meanTemperature : 15.0
    !                                        *** input vapourPressure : 10.0
    !                                        *** input insolationFraction : 0.5082
    !                                        *** output netRadiation : 2.2184 (precision 4)
    !                                        *** output netLongwaveRadiation : 5.7816 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        netLongwaveRadiation = STEFAN_BOLTZMANN_DAILY * (  &
                ((meanTemperature + ZERO_CELSIUS_IN_KELVIN) ** 4)  &
                * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE *  &
                insolationFraction)) * (BRUNT_A - (BRUNT_B *  &
                SQRT(vapourPressure))))
        netRadiation = (1.0 - albedo) * globalRadiation - netLongwaveRadiation
        !%%CyML Compute End%%
    END SUBROUTINE model_netradiation
    !%%CyML Model End%%

END MODULE
