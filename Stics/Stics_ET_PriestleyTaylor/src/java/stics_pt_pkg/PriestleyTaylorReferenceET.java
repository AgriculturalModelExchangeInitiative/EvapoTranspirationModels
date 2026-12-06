import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class PriestleyTaylorReferenceET
{
    private double alphaPT;
    public double getalphaPT()
    { return alphaPT; }

    public void setalphaPT(double _alphaPT)
    { this.alphaPT= _alphaPT; } 
    
    public PriestleyTaylorReferenceET() { }
    public void  Calculate_Model(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a,  SticsPriestleyTaylorExogenous ex)
    {
        //- Name: PriestleyTaylorReferenceET -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Priestley-Taylor reference evapotranspiration
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: equilibriumEvaporation
    //                          ** description : equilibrium evaporation; STICS eeq
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : -10
    //                          ** max : 30
    //                          ** default : 1.2082
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: alphaPT
    //                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 3
    //                          ** default : 1.26
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: referenceEvapotranspiration
    //                          ** description : Priestley-Taylor reference evapotranspiration; STICS tetp
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : rate
    //                          ** min : 0
    //                          ** max : 30
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
        double equilibriumEvaporation = a.getequilibriumEvaporation();
        double referenceEvapotranspiration;
        referenceEvapotranspiration = priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT);
        r.setreferenceEvapotranspiration(referenceEvapotranspiration);
    }
    public static double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt)
    {
        double res_cyml;
        res_cyml = Math.max(equilibrium_evaporation * alpha_pt, 0.0d);
        return res_cyml;
    }
}