import pygame
import random
import sys
import time

pygame.init()
pygame.mixer.init()

shotSound = pygame.mixer.Sound("shot.mp3")
hitSound = pygame.mixer.Sound("hit.mp3")
gameOverSound = pygame.mixer.Sound("gameover.mp3")

WIDTH, HEIGHT = 800, 600
screen = pygame.display.set_mode((WIDTH, HEIGHT))
pygame.display.set_caption("Стрельба по мишеням")

WHITE = (255, 255, 255)
BLACK = (0, 0, 0)
GREEN = (0, 255, 0)

TARGET_RADIUS = 30
GameTime = 5

font = pygame.font.SysFont(None, 36)
big_font = pygame.font.SysFont(None, 72)

bg = pygame.transform.scale(pygame.image.load("background.jpg"), (WIDTH, HEIGHT))
class Target(pygame.sprite.Sprite):
    def __init__(self):
        super().__init__()
        self.image = pygame.transform.scale(pygame.image.load("target.png"), (TARGET_RADIUS*2, TARGET_RADIUS*2))
        self.rect = self.image.get_rect()
        self.respawn()

    def respawn(self):
        self.rect.center = (
            random.randint(TARGET_RADIUS, WIDTH - TARGET_RADIUS),
            random.randint(TARGET_RADIUS, HEIGHT - TARGET_RADIUS)
        )

class Bullet(pygame.sprite.Sprite):
    def __init__(self, pos):
        super().__init__()
        self.image = pygame.Surface((10, 10), pygame.SRCALPHA)
        pygame.draw.circle(self.image, BLACK, (5, 5), 5)
        self.rect = self.image.get_rect(center=pos)

target = Target()
targets = pygame.sprite.Group(target)
bullets = pygame.sprite.Group()

score = 0
startTime = time.time()
gameTimeOver = False
gameOverSoundPlayed = False

clock = pygame.time.Clock()
running = True

while running:
    screen.blit(bg, (0, 0))
    TimeForGame = time.time() - startTime
    remainingTime = max(0, GameTime - TimeForGame)

    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            running = False

        if not gameTimeOver and event.type == pygame.MOUSEBUTTONDOWN:
            shotSound.play()
            bullet = Bullet(event.pos)
            bullets.add(bullet)

            if pygame.sprite.spritecollideany(bullet, targets):
                hitSound.play()
                score += 1
                target.respawn()

    if remainingTime <= 0 and not gameTimeOver:
        gameTimeOver = True
        if not gameOverSoundPlayed:
            gameOverSound.play()
            gameOverSoundPlayed = True

    if not gameTimeOver:
        targets.draw(screen)
        bullets.draw(screen)

    score_text = font.render(f"Очки: {score}", True, BLACK)
    screen.blit(score_text, (10, 10))

    bar_width = int((remainingTime / GameTime) * WIDTH)
    pygame.draw.rect(screen, GREEN, (0, 0, bar_width, 10))

    if gameTimeOver:
        game_over_text = big_font.render("Время вышло!", True, WHITE)
        screen.blit(game_over_text, (WIDTH // 2 - 200, HEIGHT // 2 - 50))
        points_text = big_font.render(f"Количество очков: {score}", True, GREEN)
        screen.blit(points_text, (WIDTH // 2 - 200, HEIGHT // 2))

    pygame.display.flip()
    clock.tick(60)

pygame.quit()
sys.exit()
