"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToNetRadiationEquilibrium(Step):
    """Map inputs required by NetRadiationEquilibrium."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.stics_priestley_taylor_original.inputs.globalRadiation'}, 'albedo': {'Description': 'surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['albedo']"}, 'latentHeat': {'Description': 'latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}, 'transmissionCoefficient': {'Description': 'shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['transmissionCoefficient']"}, 'netLongwaveConstant': {'Description': 'constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': "status.allparameters['netLongwaveConstant']"}}

    def getoutputslist(self):
        return {'NetRadiationEquilibrium.globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation_equilibrium.inputs.globalRadiation'}, 'NetRadiationEquilibrium.albedo': {'Description': 'surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['albedo']"}, 'NetRadiationEquilibrium.latentHeat': {'Description': 'latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}, 'NetRadiationEquilibrium.transmissionCoefficient': {'Description': 'shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['transmissionCoefficient']"}, 'NetRadiationEquilibrium.netLongwaveConstant': {'Description': 'constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': "status.allparameters['netLongwaveConstant']"}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'net_radiation_equilibrium'):
            status.net_radiation_equilibrium = Printable()
        model = status.net_radiation_equilibrium
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_original'):
            status.stics_priestley_taylor_original = Printable()
        model = status.stics_priestley_taylor_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['albedo'] = status.allparameters['albedo']
        status.allparameters['latentHeat'] = status.allparameters['latentHeat']
        status.allparameters['transmissionCoefficient'] = status.allparameters['transmissionCoefficient']
        status.allparameters['netLongwaveConstant'] = status.allparameters['netLongwaveConstant']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.net_radiation_equilibrium.inputs.globalRadiation = status.stics_priestley_taylor_original.inputs.globalRadiation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.net_radiation_equilibrium.inputs.globalRadiation = status.stics_priestley_taylor_original.inputs.globalRadiation
        return status
