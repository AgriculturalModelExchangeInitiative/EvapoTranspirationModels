
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       
using SiriusQualitySticsPriestleyTaylorStd.DomainClass;
namespace SiriusQualitySticsPriestleyTaylorStd.Strategies
{
    public class PsychrometricConstantFromLatentHeat : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public PsychrometricConstantFromLatentHeat()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 2.45;
            v1.Description = "latent heat of vaporisation; one of the three AgMIP ET2 treatment levels";
            v1.Id = 0;
            v1.MaxValue = 3.0;
            v1.MinValue = 2.0;
            v1.Name = "latentHeat";
            v1.Size = 1;
            v1.Units = "MJ kg-1";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd1.PropertyName = "psychrometricConstant";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd1);
            mo0_0.Outputs=_outputs0_0;
            //Associated strategies
            List<string> lAssStrat0_0 = new List<string>();
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            //Adding the modeling options to the modeling options manager
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();

        }

        public string Description
        {
            get { return "Gives the psychrometric constant that the AgMIP ET2 protocol pairs with each of its three latent-heat levels, so that no caller has to carry the pairing. The protocol prescribes the three couples outright, lambda 2.45 / 2.49 / 2.43 MJ kg-1 with PSYCON 0.0648 / 0.0637 / 0.0653 kPa degC-1, and this unit returns them to the digit, converted to the mbar degC-1 that the STICS chain uses. No continuous formula reproduces all three exactly: each couple implies a slightly different pressure through FAO-56 eqn 8, 97.481 / 97.391 / 97.432 kPa, because the prescribed values are rounded to four decimals. The levels are therefore matched, not computed, and matched exactly: the study prescribes the latent heat, so lambda reaches this unit as the very constant one of the three levels was written with, and no tolerance is needed to recognise it. Anything else is not a protocol level. Outside the three levels the unit returns -1, which is outside the declared range and cannot be mistaken for a psychrometric constant. It does not fall back to FAO-56 eqn 8: a continuous formula reaches the prescribed values only to 0.05 per cent, so it would answer a protocol level with a number that is not the protocol's, and it would hide the one case this unit must make loud. The study prescribes the latent heat, so lambda is always one of the three levels; a value that is not says the caller has left the exercise, most likely by letting LatentHeatOfVaporization compute the latent heat from the daily temperature, and that is worth stopping on rather than smoothing over. This unit replaces PsychrometricConstant wherever the latent heat is a treatment factor: the 0.65 of the STICS formula lumps in a fixed latent heat, so varying lambda while leaving gamma on 0.65 * P / 1000 is internally inconsistent, which is exactly what the protocol pairing repairs." ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Crop2ML translation for the AgMIP Wheat ET study 2");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "INRAE "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState),  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.

        public double latentHeat
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("latentHeat");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'latentHeat' not found (or found null) in strategy 'PsychrometricConstantFromLatentHeat'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("latentHeat");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'latentHeat' not found in strategy 'PsychrometricConstantFromLatentHeat'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; one of the three AgMIP ET2 treatment levels";
            latentHeatVarInfo.MaxValue = 3.0;
            latentHeatVarInfo.MinValue = 2.0;
            latentHeatVarInfo.DefaultValue = 2.45;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _latentHeatVarInfo = new VarInfo();
        public static VarInfo latentHeatVarInfo
        {
            get { return _latentHeatVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r2);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private double _latentHeat;
        public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }
    /// <summary>
    /// Constructor of the PsychrometricConstantFromLatentHeat component")
    /// </summary>  
    public PsychrometricConstantFromLatentHeat() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
        {
            //- Name: PsychrometricConstantFromLatentHeat -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Psychrometric constant paired with the latent heat of vaporisation
    //            * Authors: Crop2ML translation for the AgMIP Wheat ET study 2
    //            * Reference: AgMIP_Wheat_ET2_phase1_AMEI_protocol.docx, sensitivity-analysis section: "PSYCON (0.0648; 0.0637; 0.0653) with the respective 1st, 2nd and 3rd values of lambda"; fallback is FAO-56 eqn 8
    //            * Institution: INRAE
    //            * ExtendedDescription: Gives the psychrometric constant that the AgMIP ET2 protocol pairs with each of its three latent-heat levels, so that no caller has to carry the pairing. The protocol prescribes the three couples outright, lambda 2.45 / 2.49 / 2.43 MJ kg-1 with PSYCON 0.0648 / 0.0637 / 0.0653 kPa degC-1, and this unit returns them to the digit, converted to the mbar degC-1 that the STICS chain uses. No continuous formula reproduces all three exactly: each couple implies a slightly different pressure through FAO-56 eqn 8, 97.481 / 97.391 / 97.432 kPa, because the prescribed values are rounded to four decimals. The levels are therefore matched, not computed, and matched exactly: the study prescribes the latent heat, so lambda reaches this unit as the very constant one of the three levels was written with, and no tolerance is needed to recognise it. Anything else is not a protocol level. Outside the three levels the unit returns -1, which is outside the declared range and cannot be mistaken for a psychrometric constant. It does not fall back to FAO-56 eqn 8: a continuous formula reaches the prescribed values only to 0.05 per cent, so it would answer a protocol level with a number that is not the protocol's, and it would hide the one case this unit must make loud. The study prescribes the latent heat, so lambda is always one of the three levels; a value that is not says the caller has left the exercise, most likely by letting LatentHeatOfVaporization compute the latent heat from the daily temperature, and that is worth stopping on rather than smoothing over. This unit replaces PsychrometricConstant wherever the latent heat is a treatment factor: the 0.65 of the STICS formula lumps in a fixed latent heat, so varying lambda while leaving gamma on 0.65 * P / 1000 is internally inconsistent, which is exactly what the protocol pairing repairs.
    //            * ShortDescription: Psychrometric constant paired with the latent heat, as the AgMIP ET2 protocol prescribes, in mbar degC-1
            //- inputs:
    //            * name: latentHeat
    //                          ** description : latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 2.0
    //                          ** max : 3.0
    //                          ** default : 2.45
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
            //- outputs:
    //            * name: psychrometricConstant
    //                          ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : -1
    //                          ** max : 1
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
            double psychrometricConstant;
            double PROTOCOL_LATENT_HEAT_1 = 2.45;
            double PROTOCOL_LATENT_HEAT_2 = 2.49;
            double PROTOCOL_LATENT_HEAT_3 = 2.43;
            double PROTOCOL_PSYCON_1 = 0.648;
            double PROTOCOL_PSYCON_2 = 0.637;
            double PROTOCOL_PSYCON_3 = 0.653;
            double NOT_A_PROTOCOL_LEVEL = -1.0;
            if (latentHeat == PROTOCOL_LATENT_HEAT_1)
            {
                psychrometricConstant = PROTOCOL_PSYCON_1;
            }
            else if ( latentHeat == PROTOCOL_LATENT_HEAT_2)
            {
                psychrometricConstant = PROTOCOL_PSYCON_2;
            }
            else if ( latentHeat == PROTOCOL_LATENT_HEAT_3)
            {
                psychrometricConstant = PROTOCOL_PSYCON_3;
            }
            else
            {
                psychrometricConstant = NOT_A_PROTOCOL_LEVEL;
            }
            a.psychrometricConstant= psychrometricConstant;
        }
    }
}