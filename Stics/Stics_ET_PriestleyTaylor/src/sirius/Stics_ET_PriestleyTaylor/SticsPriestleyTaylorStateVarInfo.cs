
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylor.DomainClass
                                {
                                    public class SticsPriestleyTaylorStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPriestleyTaylorStateVarInfo()
                                        {
                                            SticsPriestleyTaylorStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }