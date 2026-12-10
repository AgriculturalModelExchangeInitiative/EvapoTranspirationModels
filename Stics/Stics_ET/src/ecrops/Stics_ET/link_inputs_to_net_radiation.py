"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToNetRadiation(Step):
    """Map inputs required by NetRadiation."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.stics_penman_original.inputs.globalRadiation'}, 'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.stics_penman_original.inputs.meanTemperature'}, 'vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.stics_penman_original.inputs.vapourPressure'}, 'albedo': {'Description': 'surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['albedo']"}, 'InsolationFraction.insolationFraction': {'Description': 'relative insolation fraction; STICS fracinsol', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': 'status.insolation_fraction.outputs.insolationFraction'}}

    def getoutputslist(self):
        return {'NetRadiation.globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation.inputs.globalRadiation'}, 'NetRadiation.meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.net_radiation.inputs.meanTemperature'}, 'NetRadiation.vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.net_radiation.inputs.vapourPressure'}, 'NetRadiation.albedo': {'Description': 'surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['albedo']"}, 'NetRadiation.insolationFraction': {'Description': 'relative insolation fraction; STICS fracinsol', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': 'status.net_radiation.inputs.insolationFraction'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'insolation_fraction'):
            status.insolation_fraction = Printable()
        model = status.insolation_fraction
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'net_radiation'):
            status.net_radiation = Printable()
        model = status.net_radiation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_original'):
            status.stics_penman_original = Printable()
        model = status.stics_penman_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['albedo'] = status.allparameters['albedo']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.net_radiation.inputs.globalRadiation = status.stics_penman_original.inputs.globalRadiation
        status.net_radiation.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        status.net_radiation.inputs.vapourPressure = status.stics_penman_original.inputs.vapourPressure
        status.net_radiation.inputs.insolationFraction = status.insolation_fraction.outputs.insolationFraction
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.net_radiation.inputs.globalRadiation = status.stics_penman_original.inputs.globalRadiation
        status.net_radiation.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        status.net_radiation.inputs.vapourPressure = status.stics_penman_original.inputs.vapourPressure
        status.net_radiation.inputs.insolationFraction = status.insolation_fraction.outputs.insolationFraction
        return status
