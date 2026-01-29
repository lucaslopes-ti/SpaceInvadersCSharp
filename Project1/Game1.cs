using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Project1
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D _pixel;

        Vector2 _posicaoNave;
        float _velocidade = 500f;

        List<Vector2> _tiros = new List<Vector2>();
        float _tempoTiro = 0f;

        List<Vector2> _inimigos = new List<Vector2>();
        float _tempoSpawn = 0f;
        Random _random = new Random();

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _posicaoNave = new Vector2(350, 400);
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var kstate = Keyboard.GetState();

            if (kstate.IsKeyDown(Keys.Left)) _posicaoNave.X -= _velocidade * dt;
            if (kstate.IsKeyDown(Keys.Right)) _posicaoNave.X += _velocidade * dt;

            _tempoTiro += dt;
            if (kstate.IsKeyDown(Keys.Space) && _tempoTiro > 0.2f)
            {
                _tiros.Add(new Vector2(_posicaoNave.X + 20, _posicaoNave.Y));
                _tempoTiro = 0f;
            }

            for (int i = 0; i < _tiros.Count; i++)
            {
                _tiros[i] = new Vector2(_tiros[i].X, _tiros[i].Y - 600f * dt);
            }

            _tempoSpawn += dt;
            if (_tempoSpawn > 1.0f)
            {
                float xAleatorio = _random.Next(0, 750);
                _inimigos.Add(new Vector2(xAleatorio, -50));
                _tempoSpawn = 0f;
            }

            for (int i = _inimigos.Count - 1; i >= 0; i--)
            {
                _inimigos[i] = new Vector2(_inimigos[i].X, _inimigos[i].Y + 300f * dt);

                Rectangle rInimigo = new Rectangle((int)_inimigos[i].X, (int)_inimigos[i].Y, 40, 40);

                for (int j = _tiros.Count - 1; j >= 0; j--)
                {
                    Rectangle rTiro = new Rectangle((int)_tiros[j].X, (int)_tiros[j].Y, 10, 20);

                    if (rInimigo.Intersects(rTiro))
                    {
                        _inimigos.RemoveAt(i);
                        _tiros.RemoveAt(j);
                        break;
                    }
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();

            _spriteBatch.Draw(_pixel,
                new Rectangle((int)_posicaoNave.X, (int)_posicaoNave.Y, 40, 40),
                Color.Green);

            foreach (var tiro in _tiros)
            {
                _spriteBatch.Draw(_pixel,
                    new Rectangle((int)tiro.X, (int)tiro.Y, 10, 20),
                    Color.Yellow);
            }

            foreach (var inimigo in _inimigos)
            {
                _spriteBatch.Draw(_pixel,
                    new Rectangle((int)inimigo.X, (int)inimigo.Y, 40, 40),
                    Color.Red);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
