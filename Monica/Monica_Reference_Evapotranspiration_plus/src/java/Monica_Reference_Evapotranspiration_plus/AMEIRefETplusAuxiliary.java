import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class AMEIRefETplusAuxiliary
{
    private double stomata_resistance;
    private double declination;
    private double astronomic_daylength;
    private double effective_daylength;
    private double photoperiodic_daylength;
    private double actual_global_radiation;
    private double clear_day_radiation;
    private double overcast_day_radiation;
    private double phot_act_radiation_mean;
    private double reference_evapotranspiration;
    private double extraterrestrial_radiation;
    private double saturated_vapor_pressure;
    private double vapor_pressure;
    private double net_radiation;
    private double saturation_vapor_pressure_deficit;
    
    public AMEIRefETplusAuxiliary() { }
    
    public AMEIRefETplusAuxiliary(AMEIRefETplusAuxiliary toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.stomata_resistance = toCopy.getstomata_resistance();
            this.declination = toCopy.getdeclination();
            this.astronomic_daylength = toCopy.getastronomic_daylength();
            this.effective_daylength = toCopy.geteffective_daylength();
            this.photoperiodic_daylength = toCopy.getphotoperiodic_daylength();
            this.actual_global_radiation = toCopy.getactual_global_radiation();
            this.clear_day_radiation = toCopy.getclear_day_radiation();
            this.overcast_day_radiation = toCopy.getovercast_day_radiation();
            this.phot_act_radiation_mean = toCopy.getphot_act_radiation_mean();
            this.reference_evapotranspiration = toCopy.getreference_evapotranspiration();
            this.actual_global_radiation = toCopy.getactual_global_radiation();
            this.extraterrestrial_radiation = toCopy.getextraterrestrial_radiation();
            this.saturated_vapor_pressure = toCopy.getsaturated_vapor_pressure();
            this.vapor_pressure = toCopy.getvapor_pressure();
            this.net_radiation = toCopy.getnet_radiation();
            this.saturation_vapor_pressure_deficit = toCopy.getsaturation_vapor_pressure_deficit();
        }
    }
    public double getstomata_resistance()
    { return stomata_resistance; }

    public void setstomata_resistance(double _stomata_resistance)
    { this.stomata_resistance= _stomata_resistance; } 
    
    public double getdeclination()
    { return declination; }

    public void setdeclination(double _declination)
    { this.declination= _declination; } 
    
    public double getastronomic_daylength()
    { return astronomic_daylength; }

    public void setastronomic_daylength(double _astronomic_daylength)
    { this.astronomic_daylength= _astronomic_daylength; } 
    
    public double geteffective_daylength()
    { return effective_daylength; }

    public void seteffective_daylength(double _effective_daylength)
    { this.effective_daylength= _effective_daylength; } 
    
    public double getphotoperiodic_daylength()
    { return photoperiodic_daylength; }

    public void setphotoperiodic_daylength(double _photoperiodic_daylength)
    { this.photoperiodic_daylength= _photoperiodic_daylength; } 
    
    public double getactual_global_radiation()
    { return actual_global_radiation; }

    public void setactual_global_radiation(double _actual_global_radiation)
    { this.actual_global_radiation= _actual_global_radiation; } 
    
    public double getclear_day_radiation()
    { return clear_day_radiation; }

    public void setclear_day_radiation(double _clear_day_radiation)
    { this.clear_day_radiation= _clear_day_radiation; } 
    
    public double getovercast_day_radiation()
    { return overcast_day_radiation; }

    public void setovercast_day_radiation(double _overcast_day_radiation)
    { this.overcast_day_radiation= _overcast_day_radiation; } 
    
    public double getphot_act_radiation_mean()
    { return phot_act_radiation_mean; }

    public void setphot_act_radiation_mean(double _phot_act_radiation_mean)
    { this.phot_act_radiation_mean= _phot_act_radiation_mean; } 
    
    public double getreference_evapotranspiration()
    { return reference_evapotranspiration; }

    public void setreference_evapotranspiration(double _reference_evapotranspiration)
    { this.reference_evapotranspiration= _reference_evapotranspiration; } 
    
    public double getextraterrestrial_radiation()
    { return extraterrestrial_radiation; }

    public void setextraterrestrial_radiation(double _extraterrestrial_radiation)
    { this.extraterrestrial_radiation= _extraterrestrial_radiation; } 
    
    public double getsaturated_vapor_pressure()
    { return saturated_vapor_pressure; }

    public void setsaturated_vapor_pressure(double _saturated_vapor_pressure)
    { this.saturated_vapor_pressure= _saturated_vapor_pressure; } 
    
    public double getvapor_pressure()
    { return vapor_pressure; }

    public void setvapor_pressure(double _vapor_pressure)
    { this.vapor_pressure= _vapor_pressure; } 
    
    public double getnet_radiation()
    { return net_radiation; }

    public void setnet_radiation(double _net_radiation)
    { this.net_radiation= _net_radiation; } 
    
    public double getsaturation_vapor_pressure_deficit()
    { return saturation_vapor_pressure_deficit; }

    public void setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit)
    { this.saturation_vapor_pressure_deficit= _saturation_vapor_pressure_deficit; } 
    
}