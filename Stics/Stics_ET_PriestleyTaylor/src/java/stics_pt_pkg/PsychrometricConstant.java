import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class PsychrometricConstant
{
    private double atmosphericPressure;
    public double getatmosphericPressure()
    { return atmosphericPressure; }

    public void setatmosphericPressure(double _atmosphericPressure)
    { this.atmosphericPressure= _atmosphericPressure; } 
    
    public PsychrometricConstant() { }
    public void  Calculate_Model(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a,  SticsPriestleyTaylorExogenous ex)
    {
        //- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Psychrometric constant
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: atmosphericPressure
    //                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 500
    //                          ** max : 1100
    //                          ** default : 1000.0
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: psychrometricConstant
    //                          ** description : psychrometric constant; STICS gamma
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
        double psychrometricConstant;
        psychrometricConstant = 0.65d * atmosphericPressure / 1000.0d;
        a.setpsychrometricConstant(psychrometricConstant);
    }
}