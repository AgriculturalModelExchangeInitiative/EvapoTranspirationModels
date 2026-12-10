import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class StomataResistance
{
    private double saturation_beta;
    public double getsaturation_beta()
    { return saturation_beta; }

    public void setsaturation_beta(double _saturation_beta)
    { this.saturation_beta= _saturation_beta; } 
    
    private double stomata_conductance_alpha;
    public double getstomata_conductance_alpha()
    { return stomata_conductance_alpha; }

    public void setstomata_conductance_alpha(double _stomata_conductance_alpha)
    { this.stomata_conductance_alpha= _stomata_conductance_alpha; } 
    
    private Integer carboxylation_pathway;
    public Integer getcarboxylation_pathway()
    { return carboxylation_pathway; }

    public void setcarboxylation_pathway(Integer _carboxylation_pathway)
    { this.carboxylation_pathway= _carboxylation_pathway; } 
    
    public StomataResistance() { }
    public void  Calculate_Model(EvapotranspirationState s, EvapotranspirationState s1, EvapotranspirationRate r, EvapotranspirationAuxiliary a,  EvapotranspirationExogenous ex)
    {
        //- Name: StomataResistance -Version: 1, -Time step: 1
        //- Description:
    //            * Title: MONICA stomata resistance
    //            * Authors: Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)
    //            * Reference: 
    //        
    //            * Institution: ZALF e.V.
    //            * ExtendedDescription: 
    //        
    //            * ShortDescription: Calculates the MONICA reference evapotranspiration
        //- inputs:
    //            * name: saturation_beta
    //                          ** description : Original: Yu et al. 2001; beta = 3.5
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 2.5
    //                          ** unit : 
    //            * name: stomata_conductance_alpha
    //                          ** description : Original: Yu et al. 2001; alpha = 0.06 mol/m2/s
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 40
    //                          ** unit : mmol/m2/s
    //            * name: carboxylation_pathway
    //                          ** description : Is it a C3 (=1) or C4 (=2) crop. (0 = no crop)
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : INT
    //                          ** max : 2
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : dimensionless
    //            * name: atmospheric_co2_concentration
    //                          ** description : CO2 concentration in the atmosphere. Optional if no crop.
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 430
    //                          ** unit : ppm
    //            * name: saturation_vapor_pressure_deficit
    //                          ** description : saturation_vapor_pressure_deficit
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //            * name: gross_photosynthesis_reference_mol
    //                          ** description : gross_photosynthesis_reference_mol (-1 = not supplied = no crop)
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : -1
    //                          ** unit : [mol m-2 s-1] or [cm3 cm-2 s-1]
        //- outputs:
    //            * name: stomata_resistance
    //                          ** description : stomata resistance (FAO default value is 100, 0 if there is no crop)
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 1000000
    //                          ** min : 0
    //                          ** unit : s/m
        double atmospheric_co2_concentration = ex.getatmospheric_co2_concentration();
        double saturation_vapor_pressure_deficit = a.getsaturation_vapor_pressure_deficit();
        double gross_photosynthesis_reference_mol = a.getgross_photosynthesis_reference_mol();
        double stomata_resistance;
        if (carboxylation_pathway > 0)
        {
            if (gross_photosynthesis_reference_mol <= 0.0d)
            {
                stomata_resistance = 999999.9d;
            }
            else if ( carboxylation_pathway == 1)
            {
                stomata_resistance = atmospheric_co2_concentration * (1.0d + (saturation_vapor_pressure_deficit / saturation_beta)) / (stomata_conductance_alpha * gross_photosynthesis_reference_mol);
            }
            else
            {
                stomata_resistance = atmospheric_co2_concentration * (1.0d + (saturation_vapor_pressure_deficit / saturation_beta)) / (stomata_conductance_alpha * gross_photosynthesis_reference_mol);
            }
        }
        else
        {
            stomata_resistance = 0.0d;
        }
        a.setstomata_resistance(stomata_resistance);
    }
}