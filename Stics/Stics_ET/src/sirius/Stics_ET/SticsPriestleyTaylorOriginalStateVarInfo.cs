
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorOriginal.DomainClass
                                {
                                    public class SticsPriestleyTaylorOriginalStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPriestleyTaylorOriginalStateVarInfo()
                                        {
                                            SticsPriestleyTaylorOriginalStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorOriginalState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorOriginalState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }