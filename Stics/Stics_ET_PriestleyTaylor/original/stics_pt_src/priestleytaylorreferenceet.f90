MODULE Priestleytaylorreferenceetmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_priestleytaylorreferenceet(equilibriumEvaporation, &
        alphaPT, &
        referenceEvapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: equilibriumEvaporation
        REAL, INTENT(IN) :: alphaPT
        REAL, INTENT(OUT) :: referenceEvapotranspiration
        !%%CyML Description Begin%%
        !- Name: PriestleyTaylorReferenceET -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Priestley-Taylor reference evapotranspiration
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
    !            * Abstract: Priestley-Taylor reference evapotranspiration, the STICS P_codeetp = 4 path: tetp = eeq * P_alphapt, floored at zero as iniclim.f90 does. AgMIP ET2 module code STPTXX.
    !            * Institution: INRAE
    !            * ExtendedDescription: 
    !            * ShortDescription: 
        !- inputs:
    !            * name: equilibriumEvaporation
    !                          ** description : equilibrium evaporation; STICS eeq
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** default : 1.2082
    !                          ** min : -10
    !                          ** max : 30
    !                          ** unit : mm d-1
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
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
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param alphaPT : 1.26
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code
    !                          ** test : test1
    !                                        *** input equilibriumEvaporation : 1.2082
    !                                        *** output referenceEvapotranspiration : 1.5223 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        referenceEvapotranspiration =  &
                priestley_taylor_from_equilibrium(equilibriumEvaporation,  &
                alphaPT)
        !%%CyML Compute End%%
    END SUBROUTINE model_priestleytaylorreferenceet
    !%%CyML Model End%%

    FUNCTION priestley_taylor_from_equilibrium(equilibrium_evaporation,  &
            alpha_pt) RESULT(res_cyml)
        IMPLICIT NONE
        REAL, INTENT(IN) :: equilibrium_evaporation
        REAL, INTENT(IN) :: alpha_pt
        REAL:: res_cyml
        res_cyml = MAX(equilibrium_evaporation * alpha_pt, 0.0)
        RETURN
    END FUNCTION priestley_taylor_from_equilibrium

END MODULE
