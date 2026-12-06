import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class SlopeSaturationVapourPressure
{
    
    public SlopeSaturationVapourPressure() { }
    public void  Calculate_Model(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a,  SticsPriestleyTaylorExogenous ex)
    {
        //- Name: SlopeSaturationVapourPressure -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Slope of the saturation vapour pressure curve
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: meanTemperature
    //                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : -50
    //                          ** max : 60
    //                          ** default : 15.0
    //                          ** unit : degC
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: slopeVapourPressure
    //                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 100
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
        double meanTemperature = ex.getmeanTemperature();
        double slopeVapourPressure;
        slopeVapourPressure = tvar(meanTemperature + 0.5d) - tvar(meanTemperature - 0.5d);
        a.setslopeVapourPressure(slopeVapourPressure);
    }
    public static double tvar(double temperature)
    {
        double res_cyml;
        res_cyml = 6.1070d * Math.pow((1.0d + (Math.sqrt(2.0d) * Math.sin(temperature / 3.0d * (3.14159265d / 180.0d)))), 8.827d);
        return res_cyml;
    }
}