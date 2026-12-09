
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
using Evapotranspiration.DomainClass;
namespace Evapotranspiration.Strategies
{
    public class UseExtET0 : IStrategyEvapotranspiration
    {
        public UseExtET0()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd1.PropertyName = "use_external_et0";
            pd1.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd2.PropertyName = "external_et0";
            pd2.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd3.PropertyName = "internal_et0";
            pd3.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_et0).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_et0);
            _inputs0_0.Add(pd3);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd4.PropertyName = "et0";
            pd4.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.et0).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.et0);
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
            get { return "" ;}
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
            return new List<Type>() {  typeof(Evapotranspiration.DomainClass.EvapotranspirationState),  typeof(Evapotranspiration.DomainClass.EvapotranspirationState), typeof(Evapotranspiration.DomainClass.EvapotranspirationRate), typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary), typeof(Evapotranspiration.DomainClass.EvapotranspirationExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.et0.CurrentValue=a.et0;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r4 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.et0);
                if(r4.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.et0.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0.CurrentValue=a.use_external_et0;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0.CurrentValue=a.external_et0;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_et0.CurrentValue=a.internal_et0;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0);
                if(r1.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0);
                if(r2.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_et0);
                if(r3.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.internal_et0.ValueType)){prc.AddCondition(r3);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component Evapotranspiration, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(Evapotranspiration.DomainClass.EvapotranspirationState s, Evapotranspiration.DomainClass.EvapotranspirationState s1, Evapotranspiration.DomainClass.EvapotranspirationRate r, Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a, Evapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            bool use_external_et0 = a.use_external_et0;
            double external_et0 = a.external_et0;
            double internal_et0 = a.internal_et0;
            double et0;
            if (use_external_et0)
            {
                et0 = external_et0;
            }
            else
            {
                et0 = internal_et0;
            }
            a.et0= et0;
        }
    }
}