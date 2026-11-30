
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityAMEIRefETplus.DomainClass
                                {
                                    public class AMEIRefETplusStateVarInfo : IVarInfoClass
                                    {

                                        static AMEIRefETplusStateVarInfo()
                                        {
                                            AMEIRefETplusStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "AMEIRefETplusState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "AMEIRefETplusState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }