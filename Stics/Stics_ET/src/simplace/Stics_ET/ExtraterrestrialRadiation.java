package net.simplace.sim.components.Stics_ET;
import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import net.simplace.sim.model.FWSimComponent;
import net.simplace.sim.util.FWSimVarMap;
import net.simplace.sim.util.FWSimVariable;
import net.simplace.sim.util.FWSimVariable.CONTENT_TYPE;
import net.simplace.sim.util.FWSimVariable.DATA_TYPE;
import org.jdom2.Element;


public class ExtraterrestrialRadiation extends FWSimComponent
{
    private FWSimVariable<Double> latitude;
    private FWSimVariable<Integer> dayOfYear;
    private FWSimVariable<Double> extraterrestrialRadiation;
    private FWSimVariable<Double> solarDeclination;

    public ExtraterrestrialRadiation(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public ExtraterrestrialRadiation(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("latitude", "latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"degree", -90.0, 90.0, 29.652, this));
        addVariable(FWSimVariable.createSimVariable("dayOfYear", "day of year, 1 to 366; STICS reads it from the simulation date", DATA_TYPE.INT, CONTENT_TYPE.input,"d", 1, 366, 1, this));
        addVariable(FWSimVariable.createSimVariable("extraterrestrialRadiation", "daily extraterrestrial radiation; STICS rgex", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"MJ m-2 d-1", 0.0, 60.0, 0.0, this));
        addVariable(FWSimVariable.createSimVariable("solarDeclination", "solar declination", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"rad", -0.5, 0.5, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_latitude = latitude.getValue();
        Integer t_dayOfYear = dayOfYear.getValue();
        double t_extraterrestrialRadiation = extraterrestrialRadiation.getDefault();
        double t_solarDeclination = solarDeclination.getDefault();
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
        double PI = 3.14159265;
        double DEGREES_PER_HALF_TURN = 180.0;
        double DAYS_PER_YEAR = 365.0;
        double SPRING_REFERENCE_DAY = 80.0;
        double ECCENTRICITY_PHASE = 0.034;
        double OBLIQUITY_SINE = 0.3978;
        double SOLAR_CONSTANT = 1370.0;
        double SECONDS_PER_HOUR = 3600.0;
        double HOURS_PER_DAY = 24.0;
        double ECCENTRICITY_AMPLITUDE = 0.033;
        double JOULE_TO_MEGAJOULE = 1.0e-6;
        double NUMERICAL_TOLERANCE = 1.0e-8;
        day = (double)(t_dayOfYear);
        theta1 = 2.0d * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR;
        theta2 = ECCENTRICITY_PHASE * (Math.sin(2.0d * PI * day / DAYS_PER_YEAR) - Math.sin(2.0d * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR));
        t_solarDeclination = Math.asin(OBLIQUITY_SINE * Math.sin((theta1 + theta2)));
        z = t_solarDeclination;
        x = Math.sin(z);
        y = Math.sin(t_latitude * (PI / DEGREES_PER_HALF_TURN));
        solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI;
        a = -x * y / Math.sqrt((1.0d - (x * x)) * (1.0d - (y * y)));
        t_extraterrestrialRadiation = 0.0d;
        if (a < 1.0d)
        {
            val = 0.0d;
            if (a < 0.0d)
            {
                val = PI;
                if (a + 1.0d < 0.0d)
                {
                    a = -1.0d;
                }
                u = Math.sqrt((1.0d - (a * a))) / a;
                val = x * y * (val + Math.atan(u) - u);
            }
            if (Math.abs(a) < NUMERICAL_TOLERANCE)
            {
                if (Math.abs(x) < NUMERICAL_TOLERANCE)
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
            t_extraterrestrialRadiation = solar * (1.0d + (ECCENTRICITY_AMPLITUDE * Math.cos(2.0d * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE;
        }
        extraterrestrialRadiation.setValue(t_extraterrestrialRadiation, this);
        solarDeclination.setValue(t_solarDeclination, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(29.652, iFieldMap.get("ExtraterrestrialRadiation.latitude"), this);
            FWSimVariable.setValue(1, iFieldMap.get("ExtraterrestrialRadiation.dayOfYear"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(20.2, iFieldMap.get("ExtraterrestrialRadiation.extraterrestrialRadiation"), this);
            FWSimVariable.setValue(-0.4023, iFieldMap.get("ExtraterrestrialRadiation.solarDeclination"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new ExtraterrestrialRadiation(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}