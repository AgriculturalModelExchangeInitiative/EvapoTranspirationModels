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


public class LatentHeatOfVaporization extends FWSimComponent
{
    private FWSimVariable<Double> meanTemperature;
    private FWSimVariable<Boolean> prescribeLatentHeat;
    private FWSimVariable<Double> latentHeatPrescribed;
    private FWSimVariable<Double> latentHeat;

    public LatentHeatOfVaporization(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public LatentHeatOfVaporization(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("meanTemperature", "mean air temperature of the day; STICS tmoy, protocol TAVD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"degC", -50.0, 60.0, 15.0, this));
        addVariable(FWSimVariable.createSimVariable("prescribeLatentHeat", "true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does", DATA_TYPE.BOOLEAN, CONTENT_TYPE.constant,"", null, null, false, this));
        addVariable(FWSimVariable.createSimVariable("latentHeatPrescribed", "latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"MJ kg-1", 2.0, 3.0, 2.45, this));
        addVariable(FWSimVariable.createSimVariable("latentHeat", "latent heat of vaporisation; STICS L", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"MJ kg-1", 2.0, 3.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_meanTemperature = meanTemperature.getValue();
        Boolean t_prescribeLatentHeat = prescribeLatentHeat.getValue();
        double t_latentHeatPrescribed = latentHeatPrescribed.getValue();
        double t_latentHeat = latentHeat.getDefault();
        double LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0;
        double LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6;
        double JOULE_TO_MEGAJOULE = 1.0e-6;
        if (t_prescribeLatentHeat)
        {
            t_latentHeat = t_latentHeatPrescribed;
        }
        else
        {
            t_latentHeat = (LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * t_meanTemperature)) * JOULE_TO_MEGAJOULE;
        }
        latentHeat.setValue(t_latentHeat, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(false, iFieldMap.get("LatentHeatOfVaporization.prescribeLatentHeat"), this);
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeatPrescribed"), this);
            FWSimVariable.setValue(15.0, iFieldMap.get("LatentHeatOfVaporization.meanTemperature"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(2.4655, iFieldMap.get("LatentHeatOfVaporization.latentHeat"), this);
        }
        else return null;
        if(aParamIndex == 1 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(false, iFieldMap.get("LatentHeatOfVaporization.prescribeLatentHeat"), this);
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeatPrescribed"), this);
            FWSimVariable.setValue(30.0, iFieldMap.get("LatentHeatOfVaporization.meanTemperature"), this);
        }
        else if(aParamIndex ==  1 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(2.4301, iFieldMap.get("LatentHeatOfVaporization.latentHeat"), this);
        }
        else return null;
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(true, iFieldMap.get("LatentHeatOfVaporization.prescribeLatentHeat"), this);
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeatPrescribed"), this);
            FWSimVariable.setValue(15.0, iFieldMap.get("LatentHeatOfVaporization.meanTemperature"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeat"), this);
        }
        else return null;
        if(aParamIndex == 1 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(true, iFieldMap.get("LatentHeatOfVaporization.prescribeLatentHeat"), this);
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeatPrescribed"), this);
            FWSimVariable.setValue(30.0, iFieldMap.get("LatentHeatOfVaporization.meanTemperature"), this);
        }
        else if(aParamIndex ==  1 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(2.45, iFieldMap.get("LatentHeatOfVaporization.latentHeat"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new LatentHeatOfVaporization(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}