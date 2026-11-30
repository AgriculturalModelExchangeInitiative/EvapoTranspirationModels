
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityAMEIRefETplus.DomainClass
                                {
                                    public class AMEIRefETplusRateVarInfo : IVarInfoClass
                                    {

                                        static AMEIRefETplusRateVarInfo()
                                        {
                                            AMEIRefETplusRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "AMEIRefETplusRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "AMEIRefETplusRate";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }