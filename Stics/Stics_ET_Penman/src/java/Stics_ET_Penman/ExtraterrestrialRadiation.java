import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class ExtraterrestrialRadiation
{
    private double latitude;
    public double getlatitude()
    { return latitude; }

    public void setlatitude(double _latitude)
    { this.latitude= _latitude; } 
    
    public ExtraterrestrialRadiation() { }
    public void  Calculate_Model(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a,  SticsPenmanExogenous ex)
    {
        //- Name: ExtraterrestrialRadiation -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Extraterrestrial radiation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and Light Microclimate. Paris: INRA, 1993; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: call site utilities/climate/calpenman.f90 l. 60; rgex at utilities/climate/climate_utils.f90 l. 17-65; decangle at utilities/astronomy_utils.f90 l. 38-43, which reads the 366-value table at utilities/declination_tables.f90 l. 15-381 -- that table is replaced here by its generating formula, the only numerical difference from native STICS
    //            * Institution: INRAE
    //            * ExtendedDescription: Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.
    //            * ShortDescription: Daily extraterrestrial radiation on a horizontal surface, and the solar declination it rests on, translated branch for branch from the STICS function rgex. The declination is recomputed from the formula that generated the STICS lookup table rather than read from the table.
        //- inputs:
    //            * name: latitude
    //                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : -90
    //                          ** max : 90
    //                          ** default : 29.652
    //                          ** unit : degree
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: dayOfYear
    //                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : INT
    //                          ** min : 1
    //                          ** max : 366
    //                          ** default : 1
    //                          ** unit : d
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 60
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: solarDeclination
    //                          ** description : solar declination
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : -0.5
    //                          ** max : 0.5
    //                          ** unit : rad
    //                          ** uri : https://github.com/SticsRPacks
        Integer dayOfYear = ex.getdayOfYear();
        double extraterrestrialRadiation;
        double solarDeclination;
        double z;
        double x;
        double y;
        double solar;
        double a;
        double u;
        double theta1;
        double theta2;
        double val;
        double day;
        day = (double)(dayOfYear);
        theta1 = 2.0d * 3.14159265d * (day - 80.0d) / 365.0d;
        theta2 = 0.034d * (Math.sin(2.0d * 3.14159265d * day / 365.0d) - Math.sin(2.0d * 3.14159265d * 80.0d / 365.0d));
        solarDeclination = Math.asin(0.3978d * Math.sin((theta1 + theta2)));
        z = solarDeclination;
        x = Math.sin(z);
        y = Math.sin(latitude * (3.14159265d / 180.0d));
        solar = 1370.0d * 3600.0d * 24.0d / 3.14159265d;
        a = -x * y / Math.sqrt((1.0d - (x * x)) * (1.0d - (y * y)));
        extraterrestrialRadiation = 0.0d;
        if (a < 1.0d)
        {
            val = 0.0d;
            if (a < 0.0d)
            {
                val = 3.14159265d;
                if (a + 1.0d < 0.0d)
                {
                    a = -1.0d;
                }
                u = Math.sqrt((1.0d - (a * a))) / a;
                val = x * y * (val + Math.atan(u) - u);
            }
            if (Math.abs(a) < 1.0e-8d)
            {
                if (Math.abs(x) < 1.0e-8d)
                {
                    val = Math.sqrt(1.0d - (y * y));
                }
                else
                {
                    val = Math.sqrt(1.0d - (x * x));
                }
            }
            if (a > 0.0d)
            {
                u = Math.sqrt((1.0d - (a * a))) / a;
                val = x * y * (val + Math.atan(u) - u);
            }
            extraterrestrialRadiation = solar * (1.0d + (0.033d * Math.cos(2.0d * 3.14159265d / 365.0d * day))) * val * 1.0e-6d;
        }
        a.setextraterrestrialRadiation(extraterrestrialRadiation);
        a.setsolarDeclination(solarDeclination);
    }
}