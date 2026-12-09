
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
using SiriusQualityEvapotranspiration.DomainClass;
namespace SiriusQualityEvapotranspiration.Strategies
{
    public class UseExtVaporPressure : IStrategySiriusQualityEvapotranspiration
    {
        public UseExtVaporPressure()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd1.PropertyName = "use_external_vapor_pressure";
            pd1.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd2.PropertyName = "external_vapor_pressure";
            pd2.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd3.PropertyName = "internal_vapor_pressure";
            pd3.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_vapor_pressure).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_vapor_pressure);
            _inputs0_0.Add(pd3);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd4.PropertyName = "vapor_pressure";
            pd4.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.vapor_pressure).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.vapor_pressure);
            _outputs0_0.Add(pd4);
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
            _pd.Add("Creator", "Michael Berg-Mohnicke");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "ZALF e.V. "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState),  typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.vapor_pressure.CurrentValue=a.vapor_pressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.vapor_pressure);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.vapor_pressure.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure.CurrentValue=a.use_external_vapor_pressure;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure.CurrentValue=a.external_vapor_pressure;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_vapor_pressure.CurrentValue=a.internal_vapor_pressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_vapor_pressure);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_vapor_pressure.ValueType)){prc.AddCondition(r3);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualityEvapotranspiration, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        
    /// <summary>
    /// Constructor of the UseExtVaporPressure component")
    /// </summary>  
    public UseExtVaporPressure() { }
    
        public void  CalculateModel(EvapotranspirationState s, EvapotranspirationState s1, EvapotranspirationRate r, EvapotranspirationAuxiliary a, EvapotranspirationExogenous ex)
        {
            //- Name: UseExtVaporPressure -Version: 1, -Time step: 1
            //- Description:
    //            * Title: If Else unit 
    //            * Authors: Michael Berg-Mohnicke
    //            * Reference: None
    //            * Institution: ZALF e.V.
    //            * ExtendedDescription: None
    //            * ShortDescription: switches between two input values 
            //- inputs:
    //            * name: use_external_vapor_pressure
    //                          ** description : boolean condition to be met
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : BOOLEAN
    //                          ** default : false
    //                          ** unit : mm
    //            * name: external_vapor_pressure
    //                          ** description : value to be returned if condition is true
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //            * name: internal_vapor_pressure
    //                          ** description : value to be returned if condition is false
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
            //- outputs:
    //            * name: vapor_pressure
    //                          ** description : the output value
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** unit : mm
            bool use_external_vapor_pressure = a.use_external_vapor_pressure;
            double external_vapor_pressure = a.external_vapor_pressure;
            double internal_vapor_pressure = a.internal_vapor_pressure;
            double vapor_pressure;
            if (use_external_vapor_pressure)
            {
                vapor_pressure = external_vapor_pressure;
            }
            else
            {
                vapor_pressure = internal_vapor_pressure;
            }
            a.vapor_pressure= vapor_pressure;
        }
    }
}