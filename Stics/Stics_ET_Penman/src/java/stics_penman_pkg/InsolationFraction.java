import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class InsolationFraction
{
    private double angstromA;
    public double getangstromA()
    { return angstromA; }

    public void setangstromA(double _angstromA)
    { this.angstromA= _angstromA; } 
    
    private double angstromB;
    public double getangstromB()
    { return angstromB; }

    public void setangstromB(double _angstromB)
    { this.angstromB= _angstromB; } 
    
    public InsolationFraction() { }
    public void  Calculate_Model(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a,  SticsPenmanExogenous ex)
    {
        //- Name: InsolationFraction -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Relative insolation fraction
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: globalRadiation
    //                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 50
    //                          ** default : 10.0
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 60
    //                          ** default : 20.199
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromA
    //                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.18
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromB
    //                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.62
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: insolationFraction
    //                          ** description : relative insolation fraction; STICS fracinsol
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
        double globalRadiation = ex.getglobalRadiation();
        double extraterrestrialRadiation = a.getextraterrestrialRadiation();
        double insolationFraction;
        insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB;
        insolationFraction = Math.max(insolationFraction, 0.0d);
        insolationFraction = Math.min(insolationFraction, 1.0d);
        a.setinsolationFraction(insolationFraction);
    }
}