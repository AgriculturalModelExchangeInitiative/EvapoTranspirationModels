
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorStd.DomainClass
                                {
                                    public class SticsPriestleyTaylorStdStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPriestleyTaylorStdStateVarInfo()
                                        {
                                            SticsPriestleyTaylorStdStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorStdState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorStdState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }