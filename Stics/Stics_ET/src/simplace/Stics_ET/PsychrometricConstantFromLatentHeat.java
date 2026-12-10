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


public class PsychrometricConstantFromLatentHeat extends FWSimComponent
{
    private FWSimVariable<Double> latentHeat;
    private FWSimVariable<Double> psychrometricConstant;

    public PsychrometricConstantFromLatentHeat(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public PsychrometricConstantFromLatentHeat(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("latentHeat", "latent heat of vaporisation; one of the three AgMIP ET2 treatment levels", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"MJ kg-1", 2.0, 3.0, 2.45, this));
        addVariable(FWSimVariable.createSimVariable("psychrometricConstant", "psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mbar degC-1", -1.0, 1.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_latentHeat = latentHeat.getValue();
        double t_psychrometricConstant = psychrometricConstant.getDefault();
        double PROTOCOL_LATENT_HEAT_1 = 2.45;
        double PROTOCOL_LATENT_HEAT_2 = 2.49;
        double PROTOCOL_LATENT_HEAT_3 = 2.43;
        double PROTOCOL_PSYCON_1 = 0.648;
        double PROTOCOL_PSYCON_2 = 0.637;
        double PROTOCOL_PSYCON_3 = 0.653;
        double NOT_A_PROTOCOL_LEVEL = -1.0;
        if (t_latentHeat == PROTOCOL_LATENT_HEAT_1)
        {
            t_psychrometricConstant = PROTOCOL_PSYCON_1;
        }
        else if ( t_latentHeat == PROTOCOL_LATENT_HEAT_2)
        {
            t_psychrometricConstant = PROTOCOL_PSYCON_2;
        }
        else if ( t_latentHeat == PROTOCOL_LATENT_HEAT_3)
        {
            t_psychrometricConstant = PROTOCOL_PSYCON_3;
        }
        else
        {
            t_psychrometricConstant = NOT_A_PROTOCOL_LEVEL;
        }
        psychrometricConstant.setValue(t_psychrometricConstant, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(2.45, iFieldMap.get("PsychrometricConstantFromLatentHeat.latentHeat"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(0.648, iFieldMap.get("PsychrometricConstantFromLatentHeat.psychrometricConstant"), this);
        }
        else return null;
        if(aParamIndex == 1 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(2.49, iFieldMap.get("PsychrometricConstantFromLatentHeat.latentHeat"), this);
        }
        else if(aParamIndex ==  1 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(0.637, iFieldMap.get("PsychrometricConstantFromLatentHeat.psychrometricConstant"), this);
        }
        else return null;
        if(aParamIndex == 2 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(2.43, iFieldMap.get("PsychrometricConstantFromLatentHeat.latentHeat"), this);
        }
        else if(aParamIndex ==  2 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(0.653, iFieldMap.get("PsychrometricConstantFromLatentHeat.psychrometricConstant"), this);
        }
        else return null;
        if(aParamIndex == 3 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(2.6, iFieldMap.get("PsychrometricConstantFromLatentHeat.latentHeat"), this);
        }
        else if(aParamIndex ==  3 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(-1.0, iFieldMap.get("PsychrometricConstantFromLatentHeat.psychrometricConstant"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new PsychrometricConstantFromLatentHeat(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}