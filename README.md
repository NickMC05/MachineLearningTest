# MachineLearningTest --- Unity ML-Agents Setup

This project uses Unity ML-Agents to train an agent (Behavior Name:
`MoveToGoal`) with Python on Windows.

## Tested environment

The setup below reflects the working environment shown in the project
logs:

-   **OS:** Windows 10
-   **Python:** 3.10.12 (Conda environment)
-   **Unity ML-Agents Python package:** `mlagents==1.1.0`
-   **Unity ML-Agents environment package:** `mlagents-envs==1.1.0`
-   **Unity package:** `com.unity.ml-agents` 4.1.0
-   **Communicator API:** 1.5.0
-   **PyTorch:** installed as an ML-Agents dependency
-   **Training port:** 5004 by default

> **Important:** Use Python 3.10 for this setup. Do not use the Python
> 3.14 virtual environment created during earlier experiments. ML-Agents
> has version-specific dependencies, and mixing Python environments can
> cause confusing import and compatibility errors.

## 1. Install prerequisites

Install these first:

1.  [Miniconda](https://docs.conda.io/projects/miniconda/en/latest/)
2.  [Unity Hub](https://unity.com/download)
3.  A Unity Editor version compatible with the project's
    `ProjectSettings/ProjectVersion.txt`
4.  Git, if cloning the repository

Open **Anaconda Prompt** or **Miniconda Prompt** for the Python setup
commands below.

## 2. Create the Conda environment

Run these commands from the prompt:

``` bat
conda create -n mlagents python=3.10.12 -y
conda activate mlagents
python --version
```

The version command should report Python 3.10.x.

Move to the project folder:

``` bat
cd C:\Users\Kurni\Documents\GitHub\MachineLearningTest
```

Use `python -m pip` rather than a bare `pip` command where possible.
This helps ensure packages are installed into the active Conda
environment.

## 3. Install ML-Agents

Install the Python package version that matches the project's Unity
ML-Agents communication API:

``` bat
python -m pip install --upgrade pip
python -m pip install mlagents==1.1.0
```

The `mlagents==1.1.0` package installs `mlagents-envs==1.1.0` and its
required Python dependencies, including PyTorch and ONNX.

Check the installed versions:

``` bat
python -c "import sys, mlagents, mlagents_envs, torch; print('Python:', sys.version); print('ML-Agents:', mlagents.__version__); print('ML-Agents Envs:', mlagents_envs.__version__); print('PyTorch:', torch.__version__)"
mlagents-learn --help
```

If `mlagents-learn --help` displays usage information, the command-line
trainer is available.

### If `pkg_resources` is missing

If the trainer fails with
`ModuleNotFoundError: No module named 'pkg_resources'`, install a
compatible Setuptools version inside the active environment:

``` bat
python -m pip install --force-reinstall setuptools==80.9.0
python -c "import pkg_resources; print('pkg_resources OK')"
mlagents-learn --help
```

A `pkg_resources is deprecated` warning may still appear. It is a
warning, not necessarily a training failure.

### Avoid mixing Python installations

Earlier experiments used Python 3.14 and a separate Python 3.9
installation. Those environments produced dependency and protobuf
errors. Before running commands, verify the active interpreter:

``` bat
where python
where mlagents-learn
python --version
```

The paths should point into the active Conda environment, typically:

``` text
C:\Users\Kurni\miniconda3\envs\mlagents\
```

If `mlagents-learn` points to a global Python installation, reactivate
the environment and run it again. Do not install packages into the
global Python by accident.

## 4. Set up the Unity project

1.  Open Unity Hub.
2.  Choose **Add** or **Open** and select this repository's project
    folder.
3.  Open the project using the Unity Editor version recorded in
    `ProjectSettings/ProjectVersion.txt`.
4.  Wait for package resolution and scripts to finish compiling.
5.  Open the training scene.
6.  Select the Agent GameObject and inspect its **Behavior Parameters**
    component.

Verify the following:

-   **Behavior Name:** `MoveToGoal` (or the exact name used by your
    Agent).
-   **Behavior Type:** `Default` when training with Python.
-   The Agent GameObject is active in the scene.
-   The Agent has the expected observations and action configuration.
-   The Agent can receive decisions (for example, through a
    `Decision Requester` or explicit decision requests).
-   Goal and wall colliders and reward logic work as expected.
-   The Console has no runtime exceptions.

The Unity package shown in the training log is `com.unity.ml-agents`
4.1.0 and reports Communicator API 1.5.0. Keep the Unity package and
Python packages compatible; do not upgrade one side independently
without checking compatibility.

## 5. Train the agent

### Start training

In Anaconda Prompt:

``` bat
conda activate mlagents
cd C:\Users\Kurni\Documents\GitHub\MachineLearningTest
mlagents-learn --help
```

Find the trainer YAML configuration file in the repository. Then start
the trainer using its actual path. For example, if the file is
`config\MoveToGoal.yaml`:

``` bat
mlagents-learn config\MoveToGoal.yaml --run-id=MoveToGoal_01
```

If you do not have a custom YAML file, ML-Agents can use defaults, but a
project-specific config is recommended so that hyperparameters and
behavior names are explicit.

After the trainer prints that it is listening on port 5004:

1.  Return to the Unity Editor.
2.  Open the correct training scene.
3.  Press **Play**.
4.  Watch the terminal for a connection message and training progress.

If the trainer reports that `MoveToGoal` is not specified in the YAML,
make sure the YAML contains a matching behavior key. A mismatch can
cause ML-Agents to use default settings.

### Example minimal trainer configuration

If you need a starting point, create `config\MoveToGoal.yaml` with the
following configuration. Adjust the batch and buffer sizes if needed for
your observation/action setup.

``` yaml
behaviors:
  MoveToGoal:
    trainer_type: ppo
    hyperparameters:
      batch_size: 1024
      buffer_size: 10240
      learning_rate: 0.0003
      beta: 0.005
      epsilon: 0.2
      lambd: 0.95
      num_epoch: 3
    network_settings:
      normalize: false
      hidden_units: 128
      num_layers: 2
    reward_signals:
      extrinsic:
        gamma: 0.99
        strength: 1.0
    max_steps: 500000
    time_horizon: 64
    summary_freq: 50000
```

The behavior key (`MoveToGoal`) must match the Agent's **Behavior Name**
exactly.

## 6. View training progress

Training results are usually written under:

``` text
results\<run-id>\
```

For example:

``` text
results\MoveToGoal_01\
```

Look for exported `.onnx` model files and checkpoint files. Exact file
names depend on the run ID and behavior name.

To view TensorBoard metrics, open a second Anaconda Prompt and run:

``` bat
conda activate mlagents
cd C:\Users\Kurni\Documents\GitHub\MachineLearningTest
tensorboard --logdir results
```

Then open <http://localhost:6006> in a browser. Look at the environment
reward metrics to assess whether learning is improving.

## 7. Use the trained model in Unity

1.  Locate the exported `.onnx` file under the run's results folder.
2.  Copy it into a folder inside the Unity project's `Assets`, for
    example `Assets/ML-Agents/Models/`.
3.  Select the Agent GameObject.
4.  In **Behavior Parameters**, assign the model to the **Model** field.
5.  Set **Behavior Type** to `Inference Only` to test the trained policy
    without the Python trainer.
6.  Press **Play** and verify the agent's movement and reward behavior.

The observation and action specifications in Unity must match those used
during training.

## 8. Troubleshooting

### `UnityTimeOutException: The Unity environment took too long to respond`

The trainer connected, but Unity later stopped responding or
disconnected. Check:

-   Unity Editor is still running and the correct scene is in Play mode.
-   **Behavior Type** is `Default` during training.
-   Unity Console has no exceptions.
-   The Agent and its scene objects are active.
-   `OnEpisodeBegin()`, observation collection, action handling, and
    trigger/collision callbacks do not contain blocking or endless
    loops.
-   The environment resets correctly after `EndEpisode()`.
-   The Unity and Python ML-Agents versions are compatible.

The logs previously showed training reaching 100,000 steps before the
communicator exited. That indicates training had started, but it does
not guarantee a final model was exported.

### `ModuleNotFoundError: No module named 'onnxscript'`

Install the missing exporter dependency in the active environment:

``` bat
python -m pip install onnxscript
```

Then rerun training or export again as appropriate. First check whether
a model or checkpoint already exists under `results`.

### `Descriptors cannot be created directly`

This usually indicates a protobuf compatibility issue with an older
ML-Agents installation. Avoid using the old `mlagents==0.30.0`
environment for this project. Activate the Python 3.10 Conda environment
and install the matching `mlagents==1.1.0` dependencies there.

### Agent does not move

A successful trainer connection does not automatically make the Agent
move. Check that:

-   `OnActionReceived()` applies the actions to movement.
-   `CollectObservations()` supplies useful observations.
-   The Action Spec in Behavior Parameters matches the code.
-   Rewards are given for meaningful outcomes.
-   The Agent receives decisions regularly.
-   The model is assigned when testing in inference mode.

### Training starts but rewards remain flat

Check that rewards are actually being assigned and that the Agent can
reach the goal. Confirm that trigger callbacks fire, object names/tags
match, and the episode resets to a valid starting state.

## 9. Useful commands

``` bat
:: Activate the environment
conda activate mlagents

:: Confirm interpreter and package paths
where python
where mlagents-learn
python --version

:: Check installed packages
python -m pip show mlagents mlagents-envs torch protobuf grpcio

:: Test the trainer command
mlagents-learn --help

:: Start training (replace the config path if necessary)
mlagents-learn config\MoveToGoal.yaml --run-id=MoveToGoal_01

:: View training metrics
tensorboard --logdir results
```

## Notes

-   Do not commit the Conda environment or Python virtual environment
    folders (`venv/`, `.venv/`).
-   Training output under `results/` may be large; keep the exported
    model and checkpoints you need.
-   Keep the Python environment dedicated to this project to avoid
    dependency conflicts.
-   The README's example config assumes the behavior name is
    `MoveToGoal`; update it if the Agent uses a different name.
